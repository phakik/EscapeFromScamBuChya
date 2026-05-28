using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// PatrolGraph: singleton quản lý tất cả PatrolNode trong scene,
/// tự build edges bằng khoảng cách + line-of-sight + NavMesh.CalculatePath.
/// Cung cấp API để bật/tắt edge (dùng cho door unlock).
/// </summary>
[DefaultExecutionOrder(-100)]
public class PatrolGraph : MonoBehaviour
{
    public static PatrolGraph Instance { get; private set; }

    [Header("Auto Build Settings")]
    public bool autoBuildOnStart = true;
    [Tooltip("Max distance between nodes to consider connection (global cap). Node có thể override bằng connectionRadius.")]
    public float globalMaxConnectionDistance = 8f;

    [Tooltip("NavMesh path sampling: khoảng cách tối đa từ random point tới NavMesh sample (để test connectivity)")]
    public float navMeshSampleDistance = 1.0f;

    // internal registry
    private static readonly List<PatrolNode> nodes = new();

    // cache edges keys for quick lookups (nodeA->nodeB)
    // nhưng true storage vẫn là PatrolNode.edges so editor gizmo hiển thị ngon, bool chính là 
    // isWalkable - có thể đi được qua không?
    private readonly Dictionary<(PatrolNode, PatrolNode), bool> edgeMap = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        if (autoBuildOnStart)
        {
            // post-frame build để NavMesh ready
            StartCoroutine(BuildGraphNextFrame());
        }
    }

    private System.Collections.IEnumerator BuildGraphNextFrame()
    {
        yield return null;
        RebuildGraph();
    }

    #region Node registration (used by PatrolNode)
    public static void RegisterNode(PatrolNode n)
    {
        if (n == null) return;
        if (!nodes.Contains(n)) nodes.Add(n);
    }

    public static void UnregisterNode(PatrolNode n)
    {
        if (n == null) return;
        nodes.Remove(n);
    }
    #endregion

    #region Graph building
    /// <summary>
    /// Rebuild toàn bộ graph: xóa edges cũ, cho mỗi node tìm neighbor mới.
    /// Kiểm tra: distance, line-of-sight, NavMesh.CalculatePath pathComplete.
    /// </summary>
    public void RebuildGraph()
    {
        edgeMap.Clear();

        // clear node edge lists
        foreach (var n in nodes)
            n.edges.Clear();

        // brute-force O(N^2) nhưng số node thường vừa phải (20-200). Nếu map rất lớn, cần spatial partition.
        for (int i = 0; i < nodes.Count; i++)
        {
            var a = nodes[i];
            if (a == null) continue;

            for (int j = i + 1; j < nodes.Count; j++)
            {
                var b = nodes[j];
                if (b == null) continue;

                float maxConn = Mathf.Min(globalMaxConnectionDistance, Mathf.Max(a.connectionRadius, b.connectionRadius));
                float dist = Vector3.Distance(a.transform.position, b.transform.position);
                if (dist > maxConn) continue;

                // LOS check (optional per node)
                if (a.requireLineOfSight || b.requireLineOfSight)
                {
                    Vector3 dir = (b.transform.position - a.transform.position).normalized;
                    float rayDist = Mathf.Min(dist, 100f);
                    if (Physics.Raycast(a.transform.position + Vector3.up * 0.5f, dir, out RaycastHit hit, rayDist, (a.losObstacleMask | b.losObstacleMask)))
                    {
                        // nếu hit object khác b => chặn line of sight
                        if (hit.collider != null)
                        {
                            // allow if hit collider is exactly b's collider (rare)
                            // else skip
                            if (!IsColliderBelongsToNode(hit.collider, b))
                                continue;
                        }
                    }
                }

                // NavMesh path check: đảm bảo NavMesh.CalculatePath complete
                NavMeshPath path = new();
                bool hasPath = NavMesh.CalculatePath(a.transform.position, b.transform.position, NavMesh.AllAreas, path);
                if (!hasPath || path.status != NavMeshPathStatus.PathComplete)
                    continue;

                // create bidirectional edge
                AddEdge(a, b, isLocked: false);
            }
        }

        Debug.Log($"[PatrolGraph] Rebuilt graph. Node count={nodes.Count}");
    }

    // helper: is collider belongs to node's GameObject or children
    private static bool IsColliderBelongsToNode(Collider c, PatrolNode node)
    {
        if (c == null || node == null) return false;
        return c.transform.IsChildOf(node.transform) || c.transform == node.transform;
    }

    /// <summary>
    /// Add bidirectional edge (if not exists). Use to programmatically connect nodes.
    /// </summary>
    public void AddEdge(PatrolNode a, PatrolNode b, bool isLocked = false)
    {
        if (a == null || b == null || a == b) return;
        if (edgeMap.ContainsKey((a, b))) return;

        // add to map
        edgeMap[(a, b)] = !isLocked;
        edgeMap[(b, a)] = !isLocked;

        // add to node lists
        a.edges.Add(new PatrolEdge(b, isLocked));
        b.edges.Add(new PatrolEdge(a, isLocked));
    }

    /// <summary>
    /// Set edge locked/unlocked between two nodes. If edge doesn't exist,
    /// it will create one (unlocked).Use this to represent doors 
    /// opening/closing (lock=true => cannot traverse).
    /// </summary>
    public void SetEdgeLocked(PatrolNode a, PatrolNode b, bool locked)
    {
        if (a == null || b == null || a == b) return;

        // ensure edge exists
        bool exists = edgeMap.ContainsKey((a, b));
        if (!exists)
        {
            AddEdge(a, b, locked); // created with locked flag
            return;
        }

        // update map
        edgeMap[(a, b)] = !locked;
        edgeMap[(b, a)] = !locked;

        // update node lists: find and set
        UpdateNodeEdgeLockFlag(a, b, locked);
        UpdateNodeEdgeLockFlag(b, a, locked);
    }

    private void UpdateNodeEdgeLockFlag(PatrolNode from, PatrolNode to, bool locked)
    {
        for (int i = 0; i < from.edges.Count; i++)
        {
            if (from.edges[i].other == to)
            {
                var e = from.edges[i];
                e.isLocked = locked;
                from.edges[i] = e;
                return;
            }
        }
        // not found -> add
        from.edges.Add(new PatrolEdge(to, locked));
    }

    #endregion

    #region Query helpers

    /// <summary>
    /// Lấy node gần nhất trên graph tới vị trí worldPos.
    /// Nếu requireReachable==true, sẽ chỉ trả node có NavMesh path complete từ worldPos.
    /// là cách để bất kỳ vật gì trong game “bước vào graph” — bot, player, door, event,… đều cần nó.
    /// </summary>
    public PatrolNode GetNearestNode(Vector3 worldPos, bool requireReachable = true, float maxSearchDist = 50f)
    {
        PatrolNode best = null;
        float bestSqr = float.MaxValue;

        foreach (var n in nodes)
        {
            if (n == null) continue;
            float sq = (n.transform.position - worldPos).sqrMagnitude;
            if (sq > maxSearchDist * maxSearchDist) continue;

            if (requireReachable)
            {
                NavMeshPath p = new();
                if (!NavMesh.CalculatePath(worldPos, n.transform.position, NavMesh.AllAreas, p) || p.status != NavMeshPathStatus.PathComplete)
                    continue;
            }

            if (sq < bestSqr)
            {
                bestSqr = sq;
                best = n;
            }
        }

        return best;
    }

    #endregion

    #region Debug / Editor helpers
#if UNITY_EDITOR
    // gọi từ menu/inspector nếu cần
    [ContextMenu("Rebuild Graph (Editor)")]
    private void EditorRebuild()
    {
        RebuildGraph();
    }
#endif
    #endregion
}

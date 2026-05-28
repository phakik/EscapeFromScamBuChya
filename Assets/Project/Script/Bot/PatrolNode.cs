using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PatrolNode : MonoBehaviour
{
    [Header("Node Identity (tuỳ chọn)")]
    public string nodeName; // để debug dễ hơn, không bắt buộc unique
    public bool isDoorNode;

    [Header("Auto Neighbor Settings (per-node override)")]
    public float connectionRadius = 6f;   // bán kính tìm neighbor cho node này
    public bool requireLineOfSight = true; // kiểm tra raycast giữa 2 node
    public LayerMask losObstacleMask = ~0; // layers coi là chướng ngại (mặc định: tất cả)

    // Edge list do PatrolGraph quản lý — không chỉnh tay trong inspector
    [HideInInspector] public List<PatrolEdge> edges = new();

    // tiện ích dùng runtime: lấy các neighbor node bằng edge
    public IEnumerable<PatrolNode> Neighbors
    {
        get
        {
            for (int i = 0; i < edges.Count; i++)
            {
                var e = edges[i];
                if (e.other != null && !e.isLocked)
                    yield return e.other;
            }
        }
    }

    private void OnEnable()
    {
        PatrolGraph.RegisterNode(this);
        this.transform.SetParent(null);
    }

    private void OnDisable()
    {
        PatrolGraph.UnregisterNode(this);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, connectionRadius);

        Gizmos.color = Color.yellow;
        for (int i = 0; i < edges.Count; i++)
        {
            var e = edges[i];
            if (e.other == null) continue;
            Gizmos.DrawLine(transform.position, e.other.transform.position);
            // tô màu edge locked
            Vector3 mid = (transform.position + e.other.transform.position) * 0.5f;
            Gizmos.color = e.isLocked ? Color.red : Color.green;
            Gizmos.DrawSphere(mid, 0.06f);
            Gizmos.color = Color.yellow;
        }
    }
}

// Lightweight edge struct lưu neighbor + locked flag
[System.Serializable]
public struct PatrolEdge
{
    public PatrolNode other;
    public bool isLocked;

    public PatrolEdge(PatrolNode other, bool isLocked = false)
    {
        this.other = other;
        this.isLocked = isLocked;
    }
}

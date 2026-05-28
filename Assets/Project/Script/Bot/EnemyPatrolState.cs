using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolState : IState<EnemyController>
{
    private readonly float arriveThreshold;
    private readonly float revisitCooldown;
    private readonly bool avoidImmediateBacktrack;

    private readonly Dictionary<EnemyController, Dictionary<PatrolNode, float>> ownerVisitMap = new();

    public EnemyPatrolState(float arriveThreshold = 0.6f, float revisitCooldown = 15f, bool avoidImmediateBacktrack = true)
    {
        this.arriveThreshold = arriveThreshold;
        this.revisitCooldown = revisitCooldown;
        this.avoidImmediateBacktrack = avoidImmediateBacktrack;
    }

    public void OnStart(EnemyController owner)
    {
        if (owner == null || owner.Agent == null) return;

        if (!ownerVisitMap.ContainsKey(owner))
            ownerVisitMap[owner] = new Dictionary<PatrolNode, float>();

        if (owner.currentNode == null)
        {
            owner.currentNode = PatrolGraph.Instance.GetNearestNode(owner.transform.position, true);
        }

        owner.currentStateDebug = "Patrol";
        owner.Agent.speed = owner.patrolSpeed;

        TryMoveToNext(owner);
    }

    public void OnExecute(EnemyController owner)
    {
        if (owner == null || owner.Agent == null || owner.IsWaitingForDoor) return;


        owner.UpdateBlendTreeParam();

        // 1. ƯU TIÊN 1: NGHE THẤY TIẾNG ĐỘNG LÀ ĐI DÒ NGAY
        if (owner.isInvestigatingSound)
        {
            owner.ChangeState(owner.InvestigateState);
            return;
        }

        if (owner.Sensor.TryDetectForEngage())
        {
            owner.ChangeState(owner.ChaseState);
            return;
        }

        // --- CẢI TIẾN LOGIC DI CHUYỂN QUA CỬA ---
        if (!owner.Agent.pathPending && owner.Agent.remainingDistance <= arriveThreshold)
        {
            PatrolNode arrived = PatrolGraph.Instance.GetNearestNode(owner.Agent.transform.position, true);

            if (arrived != null)
            {
                MarkVisited(owner, arrived);
                owner.previousNode = owner.currentNode;
                owner.currentNode = arrived;

                // NẾU LÀ CỬA: Không dừng lại StandStill mà tìm đường đi tiếp ngay lập tức
                if (arrived.isDoorNode)
                {
                    // Tìm node tiếp theo ngay để tạo cảm giác đi xuyên qua
                    TryMoveToNext(owner);
                    return;
                }
            }

            // Nếu là node bình thường thì mới đứng lại nghỉ
            owner.ChangeState(owner.StandStillState);
        }

        owner.TryOpenDoorOnEncounter();
    }

    public void OnExit(EnemyController owner) { }

    private void TryMoveToNext(EnemyController owner)
    {
        if (owner == null || owner.Agent == null || owner.currentNode == null) return;

        List<PatrolNode> candidates = new List<PatrolNode>(owner.currentNode.Neighbors);

        if (candidates.Count == 0)
        {
            HandleStuck(owner);
            return;
        }

        PatrolNode chosen = null;
        float maxScore = float.MinValue;

        foreach (var n in candidates)
        {
            if (avoidImmediateBacktrack && owner.previousNode != null && n == owner.previousNode && candidates.Count > 1)
                continue;

            float score = CalculateHeuristicScore(owner, n);

            // ƯU TIÊN XUYÊN CỬA: Nếu đang đứng ở A, thấy B là cửa đối diện, hút Bot qua đó
            if (owner.currentNode.isDoorNode && n.isDoorNode)
            {
                score += 5000f;
            }

            if (score > maxScore)
            {
                maxScore = score;
                chosen = n;
            }
        }

        if (chosen != null)
        {
            owner.Agent.SetDestination(chosen.transform.position);
        }
    }

    private float CalculateHeuristicScore(EnemyController owner, PatrolNode targetNode)
    {
        float score = 1000f;
        var history = ownerVisitMap[owner];

        if (history.TryGetValue(targetNode, out float lastVisit))
        {
            float timeSince = Time.time - lastVisit;
            if (timeSince < revisitCooldown)
                score -= 4000f;
            else
                score += Mathf.Min(timeSince, 120f);
        }
        else
        {
            score += 2000f;
        }

        // BFS nhìn xa để dàn đều khu vực
        score += GetExplorationBonus(owner, targetNode, 2);

        return score;
    }

    private float GetExplorationBonus(EnemyController owner, PatrolNode startNode, int depth)
    {
        int unexplored = 0;
        Queue<(PatrolNode node, int d)> queue = new Queue<(PatrolNode, int)>();
        HashSet<PatrolNode> visited = new HashSet<PatrolNode>();
        var history = ownerVisitMap[owner];

        queue.Enqueue((startNode, 0));
        visited.Add(startNode);
        visited.Add(owner.currentNode);

        while (queue.Count > 0)
        {
            var (curr, d) = queue.Dequeue();
            if (d >= depth) continue;

            foreach (var neighbor in curr.Neighbors)
            {
                if (visited.Contains(neighbor)) continue;
                visited.Add(neighbor);
                if (!history.ContainsKey(neighbor)) unexplored++;
                queue.Enqueue((neighbor, d + 1));
            }
        }
        return unexplored * 300f;
    }

    private void MarkVisited(EnemyController owner, PatrolNode node)
    {
        if (owner == null || node == null) return;

        // Đánh dấu node hiện tại
        ownerVisitMap[owner][node] = Time.time;

        // --- XỬ LÝ DOOR NODE ---
        // Nếu node vừa đến là cửa, ta đánh dấu luôn các node cửa lân cận
        // để bot không quay lại quẩn quanh cái cửa đó nữa
        if (node.isDoorNode)
        {
            foreach (var neighbor in node.Neighbors)
            {
                if (neighbor.isDoorNode)
                {
                    // Đánh dấu node đối diện cũng đã vừa thăm xong
                    ownerVisitMap[owner][neighbor] = Time.time;
                }
            }
        }
    }

    private void HandleStuck(EnemyController owner)
    {
        ownerVisitMap[owner].Clear();
        var alt = PatrolGraph.Instance.GetNearestNode(owner.transform.position, true);
        if (alt != null) owner.Agent.SetDestination(alt.transform.position);
    }
}
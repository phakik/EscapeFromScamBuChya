using UnityEngine;

public class EnemyInvestigateState : IState<EnemyController>
{
    public void OnStart(EnemyController owner)
    {
        owner.currentStateDebug = "Investigate Sound";

        // Đi nhanh hơn Patrol 20% để thể hiện sự cảnh giác, nhưng không nhanh bằng Chase
        owner.Agent.speed = owner.patrolSpeed * 1.2f;

        // Khóa mục tiêu là chỗ phát ra tiếng động
        owner.Agent.SetDestination(owner.soundLocation);
        SoundManager.Instance.PlaySound3D("WTF Was That", owner.transform.position,1,0,owner.transform,owner.transform);
    }

    public void OnExecute(EnemyController owner)
    {
        if (owner == null || owner.Agent == null || owner.IsWaitingForDoor) return;

        owner.UpdateBlendTreeParam();

        // 1. CHỐT CHẶN: Nếu đang đi dò mà thấy mặt Player -> Rượt luôn!
        if (owner.Sensor.TryDetectForEngage())
        {
            owner.ChangeState(owner.ChaseState);
            return;
        }

        // 2. MỞ CỬA: Vẫn giữ khả năng mở cửa khi đi dò
        owner.TryOpenDoorOnEncounter();

        // 3. KIỂM TRA ĐẾN NƠI:
        if (!owner.Agent.pathPending && owner.Agent.remainingDistance <= owner.arriveThreshold)
        {
            // Đến nơi rồi -> Chuyển sang đứng im ngó nghiêng
            owner.ChangeState(owner.StandStillState);
        }
    }

    public void OnExit(EnemyController owner)
    {
        // Rời khỏi state điều tra thì tắt cờ đi
        owner.isInvestigatingSound = false;
    }
}
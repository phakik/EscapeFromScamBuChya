using UnityEngine;
using static AnimationController;

public class EnemyAttackState : IState<EnemyController>
{
    private EnemyController bot;
    private bool hasCaughtPlayer; // Cờ đánh dấu đã bắt được để không gọi lệnh liên tục

    public void OnStart(EnemyController owner)
    {
        bot = owner;
        hasCaughtPlayer = false;

        // Phanh gấp ngay lập tức
        bot.Agent.isStopped = true;
        bot.Agent.ResetPath();
        bot.Agent.velocity = Vector3.zero;
    }

    public void OnExecute(EnemyController owner)
    {
        // Nếu đã vồ được rồi thì đứng im chờ Cutscene
        if (hasCaughtPlayer) return;

        // Xoay mặt thẳng vào nạn nhân 
        bot.FacePosition(bot.CurrentTargetPosition, bot.turnSpeed * 2f);

        // 1. CHỐT CHẶN 1: NẾU PLAYER KHUẤT TẦM NHÌN (MẤT DẤU) -> VỀ PATROL (HOẶC CHASE)
        if (bot.isOutOfSensor)
        {
            bot.ChangeState(bot.PatrolState); 
            return;
        }

        // 2. CHỐT CHẶN 2: CÒN THẤY NHƯNG CHẠY RA KHỎI TẦM TAY -> ĐUỔI THEO TIẾP
        float sqrDist = (bot.CurrentTargetPosition - bot.transform.position).sqrMagnitude;
        if (sqrDist > bot.attackRange * bot.attackRange)
        {
            bot.ChangeState(bot.ChaseState);
            return;
        }

        // 3. VẪN THẤY + TRONG TẦM TAY -> VỒ LUÔN!
        CatchPlayer();
    }

    


    public void OnExit(EnemyController owner)
    {
        bot = null;
    }

    // ================= INTERNAL =================

    private void CatchPlayer()
    {
        hasCaughtPlayer = true;

        // 1. Khóa chết Agent
        bot.Agent.isStopped = true;
        bot.Agent.velocity = Vector3.zero;

        // 2. Chạy Animation Vồ/Dí điện (Dùng AnimAction.Attack cũ của bro)
        bot.animationController.PlayAction(AnimAction.Attack);

        // 3. Bắn Event để System/Player biết là "Toang rồi", bắt đầu chạy Cutscene!
        // (Truyền transform của con bot đi để lát nữa ép Camera của Player phải nhìn thẳng vào mặt con bot)
        ObserverEventBus.Publish(new PlayerCaughtEvent(bot.transform));
    }
}
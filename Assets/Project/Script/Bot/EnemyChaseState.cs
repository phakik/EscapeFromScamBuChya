using UnityEngine;
using UnityEngine.AI;

public class EnemyChaseState : IState<EnemyController>
{
    public void OnStart(EnemyController bot)
    {
        bot.Agent.isStopped = false;
        bot.Agent.speed = bot.MaxSpeed;
        SoundManager.Instance.PlaySound2D("Why R U Running",1);
    }

    public void OnExecute(EnemyController bot)
    {
        if (bot.IsWaitingForDoor)
        {
            return;
        }
        bot.isInvestigatingSound = false;
        bot.TryOpenDoorOnEncounter();
        bot.FacePosition(
           bot.CurrentTargetPosition,
           bot.turnSpeed
       );
        if (bot.cheatingTime >= 3f)
        {
            bot.ChangeState(bot.StandStillState);
            return;
        }
        if (bot.CurrentTargetPosition != null)
        {
            if (NavMesh.SamplePosition(bot.CurrentTargetPosition,out NavMeshHit hit,5f,NavMesh.AllAreas))
            {
                bot.Agent.SetDestination(hit.position);
            }
        }

        float sqrDist =
            (bot.CurrentTargetPosition - bot.transform.position).sqrMagnitude;
        // vào tầm đánh
        if (sqrDist <= bot.attackRange * bot.attackRange)
        {
            bot.ChangeState(bot.AttackState);
            return;
        }
    }

    public void OnExit(EnemyController bot)
    {
        // KHÔNG clear target ở đây
    }
}

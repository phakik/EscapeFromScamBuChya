using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyStandStillState : IState<EnemyController>
{
    private float _currentTargetYaw;
    private float _nextChangeTime;
    private bool _hasTarget;
    public void OnStart(EnemyController owner)
    {
        owner.StandStillTimer = 0;
        owner.StopMove();
        owner.currentStateDebug = "Ilde";

        // nhớ hướng gốc khi vừa vào StandStill
        Vector3 euler = owner.transform.eulerAngles;
        owner.idleBaseYaw = euler.y;

        // reset random look
        _hasTarget = false;
        _nextChangeTime = Time.time;
        if (owner.currentNode == null)
            return;
        if (owner.currentNode.isDoorNode)
        {
            owner.standStillDuration = 0.25f;
        }
        else
        {
            owner.standStillDuration = Random.Range(3, 10);
        }
    }

    public void OnExecute(EnemyController owner)
    {
        // 1. ƯU TIÊN 1: NGHE THẤY TIẾNG ĐỘNG LÀ ĐI DÒ NGAY
        if (owner.isInvestigatingSound)
        {
            owner.ChangeState(owner.InvestigateState);
            return;
        }

        owner.StandStillTimer += Time.deltaTime;

        //logic chase state here
        if (owner.Sensor.TryDetectForEngage())
        {
            owner.ChangeState(owner.ChaseState);
        }



        // ---- IDLE LOOK AROUND RANDOM ----
        if (owner.enableIdleRandomLook)
        {
            HandleRandomLook(owner);
        }
        if (owner.StandStillTimer >= owner.standStillDuration)
        {
            owner.ChangeState(owner.PatrolState);
        }
    }

    public void OnExit(EnemyController owner)
    {
        // nothing special for now
    }
    void HandleRandomLook(EnemyController owner)
    {
        // nếu chưa có target hoặc đã đến lúc đổi hướng mới
        if (!_hasTarget && Time.time >= _nextChangeTime)
        {
            // random offset trong [-maxAngle, maxAngle]
            float offset = Random.Range(-owner.idleMaxLookAngle, owner.idleMaxLookAngle);
            _currentTargetYaw = owner.idleBaseYaw + offset;
            _hasTarget = true;
        }

        if (_hasTarget)
        {
            // quay dần tới target yaw
            Vector3 euler = owner.transform.eulerAngles;
            float currentYaw = euler.y;

            float newYaw = Mathf.MoveTowardsAngle(
                currentYaw,
                _currentTargetYaw,
                owner.idleTurnSpeed * Time.deltaTime
            );

            owner.transform.rotation = Quaternion.Euler(0f, newYaw, 0f);

            // nếu đã gần bằng target -> đặt thời điểm đổi hướng tiếp theo
            float delta = Mathf.DeltaAngle(newYaw, _currentTargetYaw);
            if (Mathf.Abs(delta) < 1f)
            {
                _hasTarget = false;
                // sau khi tới hướng này, đứng 1 khoảng rồi mới random hướng mới
                float pause = Random.Range(owner.idleMinPause, owner.idleMaxPause);
                _nextChangeTime = Time.time + pause;
            }
        }
    }
}

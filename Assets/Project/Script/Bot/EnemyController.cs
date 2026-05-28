using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using static AnimationController;


[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{

    [Header("Idle Look Around (Random)")]
    public bool enableIdleRandomLook = true;   // bật/tắt idle nhìn quanh
    public float idleMaxLookAngle = 60f;       // lệch tối đa so với hướng gốc (độ)
    public float idleTurnSpeed = 120f;         // tốc độ quay (độ/giây)
    public float idleMinPause = 1.5f;          // thời gian tối thiểu đứng yên ở 1 hướng
    public float idleMaxPause = 3.5f;          // thời gian tối đa đứng yên ở 1 hướng

    [HideInInspector] public float idleBaseYaw;    // hướng gốc khi vào StandStill

    [Header("General")]
    public float standStillDuration = 3f;
    public float turnSpeed = 100;

    [Header("Attack")]
    public float attackRange = 3f;


    [Header("Movement")]
    public float patrolSpeed;
    public float MaxSpeed;
    public Vector3 currentSpeed;

    [Header("Animator")]
    public AnimationController animationController;


    // ================= SenSor =================
    [Header("sensor")]

    public EnemySensor Sensor;
    [HideInInspector] public NavMeshAgent Agent;
    [HideInInspector] public float StandStillTimer = 0f;
    public Vector3 CurrentTargetPosition;
    public float cheatingTime;
    public Vector3 lastTargetPos;
    public bool isOutOfSensor;

    [Header("Sound Investigation")]
    public bool isInvestigatingSound;
    public Vector3 soundLocation;


    [Header("Door Interaction")]
    public float doorCheckDistance = 1.5f;
    public LayerMask doorLayerMask;   // layer cửa (hoặc Interactable)
    [HideInInspector] public bool IsWaitingForDoor;
    [HideInInspector] public DoorInteractable WaitingDoor;
    private IEnumerator currentDoorCoroutine;

    public PatrolNode currentNode;
    public PatrolNode previousNode;



    // patrol data
    public float arriveThreshold = 0.6f;

    private StateMachine<EnemyController> _stateMachine;

    // cache các state
    public IState<EnemyController> StandStillState { get; private set; }
    public IState<EnemyController> PatrolState { get; private set; }
    public IState<EnemyController> ChaseState { get; private set; }
    public IState<EnemyController> AttackState { get; private set; }

    public IState<EnemyController> InvestigateState { get; private set; }

    public Vector3 CurrentChaseDestination { get; private set; }
    public bool HasChaseDestination { get; private set; }

    public string currentStateDebug;

    void Awake()
    {
        animationController = GetComponentInChildren<AnimationController>();
        Agent = GetComponent<NavMeshAgent>();
        Sensor = GetComponent<EnemySensor>();
        _stateMachine = new StateMachine<EnemyController>();
        StandStillState = new EnemyStandStillState();
        PatrolState = new EnemyPatrolState();
        ChaseState = new EnemyChaseState();
        AttackState = new EnemyAttackState();
        InvestigateState = new EnemyInvestigateState();
        cheatingTime = 0;
    }

    void Start()
    {
        isOutOfSensor = true;
        _stateMachine.ChangeState(StandStillState, this);
    }
    void Update()
    {
        SetTarget();
        SetCheatTimer();
        _stateMachine.Update(this);
    }
    public void SetTarget()
    {
        if (Sensor.FindNearestPlayer() != null)
        {
            CurrentTargetPosition = Sensor.FindNearestPlayer().position;
            lastTargetPos = CurrentTargetPosition;
            isOutOfSensor = false;
        }
        else
        {
            CurrentTargetPosition = lastTargetPos;
            isOutOfSensor = true;
        }
    }

    public void SetCheatTimer()
    {
        if (Sensor.TryDetectForEngage())
        {
            cheatingTime = 0;
        } 
        cheatingTime += Time.deltaTime;
    }
    public void ChangeState(IState<EnemyController> newState)
    {
        // 🔥 đảm bảo agent không bị khóa
        _stateMachine.ChangeState(newState, this);
    }

    public float UpdateBlendTreeParam()
    {
        return Agent.velocity.magnitude / MaxSpeed;
    }
    // ========= UTILITIES DÙNG CHUNG CHO CÁC STATE =========
    public void StopMove()
    {
        Agent.isStopped = true;
        currentSpeed = Agent.velocity;
        Agent.velocity = Vector3.zero;
        Agent.ResetPath();
    }


    public void InvestigateSound(Vector3 origin)
    {
        // Đánh dấu và lưu vị trí
        isInvestigatingSound = true;
        soundLocation = origin;
    }
    public void FacePosition(Vector3 worldPos, float turnSpeed)
    {
        Vector3 dir = worldPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRot,
            turnSpeed * Time.deltaTime
        );
    }

    // ========= OPEN DOOR =========

    public void TryOpenDoorOnEncounter()
    {
        if (IsWaitingForDoor || Agent == null) return;
        Vector3 origin = transform.position + Vector3.up * 1.2f;
        Vector3 dir = Agent.desiredVelocity.sqrMagnitude > 0.01f ? Agent.desiredVelocity.normalized : transform.forward;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, doorCheckDistance, doorLayerMask))
        {
            DoorInteractable door = hit.collider.GetComponentInParent<DoorInteractable>();
            if (door != null && !door.IsOpen && door.CanBeOpenedByNPC)
            {
                // start coroutine
                if (currentDoorCoroutine != null) StopCoroutine(currentDoorCoroutine);
                cheatingTime = 1f;
                currentDoorCoroutine = OpenDoorAndWaitCoroutine(door);
                animationController.PlayAction(AnimAction.Open);
                StartCoroutine(currentDoorCoroutine);
            }
        }
    }

    private IEnumerator OpenDoorAndWaitCoroutine(DoorInteractable door)
    {
        IsWaitingForDoor = true;
        StopMove();
        // stop agent to prevent banging into door
        Agent.isStopped = true;

        // request door to open (door implementation should StartCoroutine its own OpenDoorFlow)
        StartCoroutine(door.Open(this.transform, door.openAngle, door.openTime)); 

        // wait until door reports fully open (door must expose IsFullyOpen())
        float timeout = 2f;
        float start = Time.time;
        while (!door.IsFullyOpen && Time.time - start < timeout)
            yield return null;

        // wait 1 frame to allow NavMesh carve to update
        yield return null;

        // resume agent and set destination
        Agent.isStopped = false;
        Agent.velocity = currentSpeed;

        // optional: wait until agent acquires path
        start = Time.time;
        while ((Agent.pathPending || Agent.remainingDistance <= Agent.stoppingDistance + 0.05f) && Time.time - start < 1.0f)
            yield return null;

        IsWaitingForDoor = false;
        currentDoorCoroutine = null;
    }
}

using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyController))]
public class EnemySensor : MonoBehaviour
{
    [Header("Detect (VISUAL)")]
    // SỬA: Đổi Radius thành kích thước Hộp (Rộng ngang, Cao, Dài về trước)
    [SerializeField] private Vector3 detectBoxSize = new Vector3(10f, 3f, 20f);
    [SerializeField] private float boxOffsetForward = 10f; // Bằng 1/2 chiều dài (Z) để đẩy hộp lên trước mặt

    [SerializeField] private float viewAngle = 120f;
    [SerializeField] private float proximityRadius = 1.2f;
    [SerializeField] private Vector3 eyeOffset = new(0f, 1.6f, 0f);
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField] private float sightRadius = 0.2f;
    EnemyController controller;

    [Header("Detect (SOUND)")]
    [SerializeField] private float hearingMultiplier = 1f;

    private readonly Collider[] overlap = new Collider[4];
    private float viewDot;

    private void Awake()
    {
        viewDot = Mathf.Cos(viewAngle * 0.5f * Mathf.Deg2Rad);
        InvokeRepeating(nameof(TryDetectForEngage), 1, 0.2f);
        controller = GetComponent<EnemyController>();
    }

    public bool TryDetectForEngage()
    {
        Transform player = FindNearestPlayer();
        if (player != null)
        {
            if (IsInProximity(player) || HasVisual(player))
            {
                return true;
            }
        }
        return false;
    }

    public void HearNoise(Vector3 soundOrigin, float noiseRadius)
    {
        float sqrDist = (soundOrigin - transform.position).sqrMagnitude;
        float actualHearingRange = noiseRadius * hearingMultiplier;

        if (sqrDist <= actualHearingRange * actualHearingRange)
        {

            Vector3 lookDir = (soundOrigin - transform.position).normalized;
            lookDir.y = 0;
            transform.rotation = Quaternion.LookRotation(lookDir);
        }

        if (controller != null)
        {
            controller.InvestigateSound(soundOrigin);
        }
    }

    public Transform FindNearestPlayer()
    {
        // SỬA: Tính toán tâm hộp nằm ở trước mặt nhân vật
        Vector3 boxCenter = transform.position + Vector3.up * (detectBoxSize.y * 0.5f) + transform.forward * boxOffsetForward;

        // SỬA: Dùng OverlapBoxNonAlloc thay vì Sphere
        int count = Physics.OverlapBoxNonAlloc(
            boxCenter,
            detectBoxSize * 0.5f, // Unity yêu cầu truyền vào phân nửa kích thước (Half Extents)
            overlap,
            transform.rotation,
            playerLayer
        );

        if (count == 0) return null;

        Transform best = null;
        float min = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            float sqr = (overlap[i].transform.position - transform.position).sqrMagnitude;
            if (sqr < min)
            {
                min = sqr;
                best = overlap[i].transform;
            }
        }

        return best;
    }

    private bool IsInProximity(Transform t)
    {
        return (t.position - transform.position).sqrMagnitude
               <= proximityRadius * proximityRadius;
    }

#if UNITY_EDITOR
    private Vector3 dbgEye;
    private Vector3 dbgTarget;
    private Vector3 dbgDir;
    private float dbgDist;
    private bool dbgFovPass;
    private bool dbgLosPass;
#endif

    private bool HasVisual(Transform t)
    {
        Vector3 eye = transform.position + eyeOffset;
        Vector3 target = t.position;
        Vector3 dir = target - eye;

        float dist = dir.magnitude;
        if (dist < 0.1f) return true;

        dir /= dist;

        if (Vector3.Dot(transform.forward, dir) < viewDot)
            return false;

        bool blocked = Physics.SphereCast(
            eye,
            sightRadius,
            dir,
            out _,
            dist,
            obstacleMask,
            QueryTriggerInteraction.Ignore
        );

#if UNITY_EDITOR
        dbgEye = eye;
        dbgTarget = target;
        dbgDir = dir;
        dbgDist = dist;
        dbgFovPass = Vector3.Dot(transform.forward, dir) >= viewDot;
        dbgLosPass = !blocked;
#endif
        return !blocked;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // SỬA: Vẽ cái Box quét (Tàng hình) để bro dễ canh chỉnh
        Vector3 boxCenter = transform.position + Vector3.up * (detectBoxSize.y * 0.5f) + transform.forward * boxOffsetForward;
        Gizmos.color = Color.yellow;

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = Matrix4x4.TRS(boxCenter, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, detectBoxSize);
        Gizmos.matrix = oldMatrix;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, proximityRadius);

        if (!Application.isPlaying) return;

        Gizmos.color = Color.white;
        Gizmos.DrawSphere(dbgEye, 0.05f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(dbgTarget, 0.05f);

        Gizmos.color = dbgFovPass ? Color.green : Color.red;
        Gizmos.DrawLine(dbgEye, dbgEye + dbgDir * dbgDist);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(dbgEye, sightRadius);

        Vector3 end = dbgEye + dbgDir * dbgDist;
        Gizmos.DrawWireSphere(end, sightRadius);

        Gizmos.color = dbgLosPass ? Color.green : Color.red;
        Gizmos.DrawLine(dbgEye, end);

        Gizmos.color = Color.yellow;
        float fovAngle = Mathf.Acos(viewDot) * Mathf.Rad2Deg;
        Quaternion left = Quaternion.AngleAxis(-fovAngle, Vector3.up);
        Quaternion right = Quaternion.AngleAxis(fovAngle, Vector3.up);

        Gizmos.DrawLine(dbgEye, dbgEye + left * transform.forward * dbgDist);
        Gizmos.DrawLine(dbgEye, dbgEye + right * transform.forward * dbgDist);
    }
#endif
}
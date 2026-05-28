using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AnimationController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Animator animator;
    [SerializeField] private EnemyController agent;
    [Header("Params")]
    [SerializeField] private string speedParam = "Speed";

    private int speedHash;
    public enum AnimAction
    {
        Attack,
        Open,

    }


    // cache trigger hashes
    private Dictionary<AnimAction, int> actionHashes;

    private void Awake()
    {
        if (!animator)
            animator = GetComponent<Animator>();

        if (!agent)
            agent = GetComponentInParent<EnemyController>();

        speedHash = Animator.StringToHash(speedParam);
        actionHashes = new Dictionary<AnimAction, int>
        {
            { AnimAction.Attack,   Animator.StringToHash("Attack") },
            { AnimAction.Open, Animator.StringToHash("Open") },

        };
    }
    // Thêm 2 biến này lên đầu class
    private float lastFootstepTime = 0f;
    private float footstepCooldown = 0.25f; // Chống spam double-fire

    // Hàm nhận Event từ Animation
    public void PlayBotFootstep()
    {
        // 1. CHỐT CHẶN SPAM (Cooldown)
        // Dù Walk và Run có gọi cùng lúc, thằng nào gọi sau sẽ bị sút ra ngoài
        if (Time.time - lastFootstepTime < footstepCooldown) return;
        lastFootstepTime = Time.time;

        // 2. CHỐT CHẶN IDLE (Lọc bóng ma trọng số)
        // Lấy vận tốc thực tế của NavMeshAgent
        float currentSpeed = agent.Agent.speed;

        // Nếu tốc độ quá nhỏ (gần như đứng im) -> Cấm phát tiếng!
        if (currentSpeed < 0.1f) return;

        // 3. LOGIC PHÁT ÂM THANH
        float volume = 1f;
        // ĐANG CHẠY (CHASE)
        volume = 1f;
        SoundManager.Instance.PlaySound3D("Walk", transform.position, volume, 0, transform);


    }

    private void Update()
    {
        UpdateLocomotion();
    }

    private void UpdateLocomotion()
    {
        float speed01 = agent.UpdateBlendTreeParam();
        animator.SetFloat(speedHash, speed01);
    }

    // ===== ACTION API =====
    public void PlayAction(AnimAction action)
    {
        if (!actionHashes.TryGetValue(action, out int hash))
            return;

        animator.SetTrigger(hash);
    }
}

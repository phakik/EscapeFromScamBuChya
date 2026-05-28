using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using PlayerState = Player.PlayerState;

public class PlayerAnimControl : MonoBehaviour
{
    public Player player;
    public Animator animator;

    [Header("Locomotion")]
    [SerializeField] private string speedParam = "MoveSpeed";
    [SerializeField] private float speedDampTime = 0.12f;
    [SerializeField] private float velocityDeadZone = 0.05f;

    [Header("Footstep Audio")]
    [Tooltip("Tên file âm thanh bước chân trong SoundManager")]
    [SerializeField] private string footstepSoundName = "FootStep";

    private int speedHash;

    public Dictionary<PlayerState, int> actionCache;

    void Start()
    {
        player = GetComponentInParent<Player>();
        animator = GetComponent<Animator>();

        speedHash = Animator.StringToHash(speedParam);

        actionCache = new Dictionary<PlayerState, int>
        {
            { PlayerState.Open, Animator.StringToHash("Open") },
            { PlayerState.Jump, Animator.StringToHash("Jump") }
        };
    }

    void Update()
    {
        UpdateLocomotion();
    }

    // ============================
    // LOCOMOTION (FIX GIẬT ANIM)
    // ============================
    private void UpdateLocomotion()
    {
        // 1️⃣ CROUCH FLAG (KHÔNG DÙNG SPEED ĐỂ QUYẾT ĐỊNH)
        animator.SetBool(CONSTANT.CROUCHING_TAG, player.isCrouching);

        // 2️⃣ INTENT — player có đang muốn di chuyển không
        bool hasMoveInput = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f ||
                            Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;

        // 3️⃣ ACTUAL VELOCITY (BỎ TRỤC Y ĐỂ KHÔNG BỊ TRỌNG LỰC LÀM NHIỄU)
        // Chỉ lấy vận tốc trượt trên mặt phẳng X và Z
        Vector3 flatVelocity = new Vector3(player.playerRigi.linearVelocity.x, 0f, player.playerRigi.linearVelocity.z);
        float rawSpeed = flatVelocity.magnitude;

        // cắt rung khi đụng tường
        if (rawSpeed < velocityDeadZone)
            rawSpeed = 0f;

        float maxSpeed = player.isCrouching
            ? player.crouchSpeed
            : player.runSpeed;

        float speed01 = (hasMoveInput && maxSpeed > 0f)
            ? Mathf.Clamp01(rawSpeed / maxSpeed)
            : 0f;

        // 4️⃣ APPLY (SMOOTH)
        animator.SetFloat(
            speedHash,
            speed01,
            speedDampTime,
            Time.deltaTime
        );
    }

    // ============================
    // ACTIONS (JUMP / OPEN / PICKUP)
    // ============================
    public void PlayAction(PlayerState action)
    {
        if (!actionCache.TryGetValue(action, out int hash))
            return;

        animator.SetTrigger(hash);
    }

    // ============================
    // ANIMATION EVENTS (FOOTSTEP)
    // ============================

    // Hàm này sẽ được gọi từ Inspector của cửa sổ Animation
    // Thêm 2 biến này vào dưới chỗ khai báo footstepSoundName
    private float lastFootstepTime = 0f;
    private float footstepCooldown = 0.25f; // Thời gian chống gọi đúp (150 mili-giây)

    // ============================
    // ANIMATION EVENTS (FOOTSTEP)
    // ============================
    // Trong PlayerAnimControl.cs
    public void ResetFootstepCooldown(float duration)
    {
        // Đẩy thời gian phát cuối cùng về tương lai để chặn các event từ animation
        lastFootstepTime = Time.time + (duration - footstepCooldown);
    }
    public void PlayFootstep()
    {
        if (player == null || SoundManager.Instance == null) return;

        // ==========================================
        // 1. CHỐT CHẶN VẬT LÝ (KHẮC TINH CỦA LỖI NUỐT JUMP)
        // Nếu nhân vật đang có vận tốc đẩy lên trời (vừa nhảy xong) -> CẤM BƯỚC CHÂN NGAY LẬP TỨC!
        if (player.playerRigi.linearVelocity.y > 0.1f) return;
        // ==========================================

        // 2. CHỐT CHẶN DOUBLE FIRE (DEBOUNCE)
        if (Time.time - lastFootstepTime < footstepCooldown) return;
        lastFootstepTime = Time.time;

        // 3. CHỐT CHẶN CHẠM ĐẤT 
        // (Vẫn giữ lại để lỡ rơi từ trên cao xuống không bị kêu)
        if (!player.CheckGround()) return;

        Vector3 flatVelocity = new Vector3(player.playerRigi.linearVelocity.x, 0f, player.playerRigi.linearVelocity.z);
        float currentSpeed = flatVelocity.magnitude;

        if (currentSpeed < velocityDeadZone) return;

        float volume = 1f;
        float noiseRadius = 15f;

        if (player.isCrouching)
        {
            volume = 0.3f;
            noiseRadius = 3f;
        }
        else
        {
            // KHÔNG DÙNG DẤU == CHO SỐ FLOAT
            if (currentSpeed >= player.runSpeed * 0.8f)
            {
                volume = 1f;
                noiseRadius = 20f;
            }
            else
            {
                // Bro nhớ để volume walk ở mức 0.6f như cũ nhé, tiếng walk nhỏ quá (0.3) nghe k đã
                volume = 0.6f;
                noiseRadius = 10f;
            }
        }

        SoundManager.Instance.PlaySound3D(footstepSoundName, transform.position, volume, noiseRadius, player.transform);
    }
}
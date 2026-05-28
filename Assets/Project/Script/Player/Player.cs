using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed;
    public float runSpeed;
    float defaultRunSpeed;
    float defaultMoveSpeed;
    public float mouseSensitivity = 2f;
    public Rigidbody playerRigi;
    private bool canMove;
    public Camera playerCam;
    public Canvas playerCanvas;

    [Header("CheckGround")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckRadius = 0.5f;
    [SerializeField] private float groundCheckDistance = 0.5f;
    private bool wasGrounded = true;
    public float jumpForce;

    [Header("Vision")]
    [SerializeField] public Transform cameraPivot;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private float yaw;
    private float pitch;
    public bool isPuzzling;

    [Header("Death Scene Settings")]
    public bool isDead = false;

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.0f;
    [SerializeField] private float standHeight;
    [SerializeField] public float crouchSpeed;
    [SerializeField] private LayerMask ceilingMask;
    private Vector3 standCenter;

    public bool isCrouching;
    private CapsuleCollider capsule;

    [Header("Camera Crouch")]
    [SerializeField] public float standCameraHeight = 1.6f;
    [SerializeField] private float crouchCameraHeight = 1.0f;
    [SerializeField] private float cameraSmoothSpeed = 10f;

    [Header("Head Bobbing")]
    [SerializeField] private float walkBobSpeed = 10f;
    [SerializeField] private float walkBobAmount = 0.05f;
    [SerializeField] private float runBobSpeed = 14f;
    [SerializeField] private float runBobAmount = 0.1f;
    [SerializeField] private float crouchBobSpeed = 7f;
    [SerializeField] private float crouchBobAmount = 0.025f;
    private float defaultPivotY;
    private float timer;

    [Header("Landing Impact")]
    [SerializeField] private float landAmount = 0.2f;
    private float currentLandOffset;

    [Header("Camera Zoom")]
    [SerializeField] private float zoomFOV = 40f; // FOV khi zoom vào (càng nhỏ càng zoom to)
    [SerializeField] private float zoomSmoothSpeed = 10f; // Tốc độ zoom
    private float defaultFOV; // Lưu lại FOV mặc định ban đầu

    [Header("Animation")]
    public PlayerAnimControl animatorController;

    public enum PlayerState
    {
        Open,
        Jump,
    }

    void Start()
    {
        animatorController = GetComponentInChildren<PlayerAnimControl>();
        canMove = true;
        defaultRunSpeed = runSpeed;
        defaultMoveSpeed = moveSpeed;
        playerRigi = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        capsule = GetComponent<CapsuleCollider>();
        standHeight = capsule.height;
        standCenter = capsule.center;
        isPuzzling = false;
        isDead = false;

        defaultPivotY = standCameraHeight;

        // Tự động lưu lại giá trị FOV ban đầu của Camera (thường là 60)
        if (playerCam != null)
        {
            defaultFOV = playerCam.fieldOfView;
        }
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState == GameManager.GameState.Paused)
            return;

        if (isPuzzling || isDead)
        {
            return;
        }

        HandleLook();
        HandleCrouch();
        UpdateCameraHeight();
        HandleZoom(); // GỌI HÀM ZOOM Ở ĐÂY

        bool isGrounded = CheckGround();

        if (!wasGrounded && isGrounded)
        {
            TriggerLandingImpact();

            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySound3D("Landing", transform.position, 1f, 5f, transform, transform);

                if (animatorController != null)
                {
                    animatorController.ResetFootstepCooldown(0.2f);
                }
            }
        }

        if (isGrounded)
        {
            Jump();
            HandleMovement();
        }

        wasGrounded = isGrounded;
    }

    void HandleMovement()
    {
        if (canMove == false) return;

        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : moveSpeed;
        if (isCrouching)
        {
            speed = crouchSpeed;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * inputX + transform.forward * inputZ).normalized;
        Vector3 horizontalVelocity = speed * move;

        Vector3 velocity = playerRigi.linearVelocity;

        velocity.x = horizontalVelocity.x;
        velocity.z = horizontalVelocity.z;

        playerRigi.linearVelocity = velocity;
    }

    public bool CheckGround()
    {
        Vector3 origin = transform.position;

        bool hitGround = Physics.SphereCast(
            origin,
            groundCheckRadius,
            Vector3.down,
            out RaycastHit hit,
            groundCheckDistance,
            groundMask,
            QueryTriggerInteraction.Ignore
        );
        return hitGround;
    }

    void Jump()
    {
        if (isCrouching) return;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySound3D("Jumping", transform.position, 1f, 5f, transform, transform);
            }

            animatorController.PlayAction(PlayerState.Jump);
            Vector3 vel = playerRigi.linearVelocity;
            vel.y = 0f;
            playerRigi.linearVelocity = vel;
            playerRigi.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
        }
    }

    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (isCrouching)
            {
                TryStandUp();
                return;
            }
            Crouch();
        }
    }

    void Crouch()
    {
        if (isCrouching) return;
        isCrouching = true;
        capsule.height = crouchHeight;
        capsule.center = new Vector3(
            standCenter.x,
            standCenter.y - (standHeight - crouchHeight) * 0.5f,
            standCenter.z
        );
    }

    Vector3 GetColliderTop()
    {
        return transform.position
               + capsule.center
               + Vector3.up * (capsule.height * 0.5f);
    }

    void TryStandUp()
    {
        if (!isCrouching) return;

        Vector3 origin = GetColliderTop();
        float checkDistance = standHeight - capsule.height;

        bool blocked = Physics.SphereCast(
            origin,
            capsule.radius * 0.95f,
            Vector3.up,
            out _,
            checkDistance,
            ceilingMask,
            QueryTriggerInteraction.Ignore
        );

        if (blocked) return;

        isCrouching = false;
        capsule.height = standHeight;
        capsule.center = standCenter;
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yaw += mouseX;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void HandleHeadBob()
    {
        if (!CheckGround()) return;

        float horizontalSpeed = new Vector3(playerRigi.linearVelocity.x, 0, playerRigi.linearVelocity.z).magnitude;

        if (horizontalSpeed > 0.1f)
        {
            float speed = walkBobSpeed;
            float amount = walkBobAmount;

            if (isCrouching)
            {
                speed = crouchBobSpeed;
                amount = crouchBobAmount;
            }
            else if (Input.GetKey(KeyCode.LeftShift))
            {
                speed = runBobSpeed;
                amount = runBobAmount;
            }

            timer += Time.deltaTime * speed;
            float newY = Mathf.Sin(timer) * amount;
            currentLandOffset = Mathf.Lerp(currentLandOffset, newY, Time.deltaTime * cameraSmoothSpeed);
        }
        else
        {
            timer = 0;
            currentLandOffset = Mathf.Lerp(currentLandOffset, 0, Time.deltaTime * cameraSmoothSpeed);
        }
    }

    void TriggerLandingImpact()
    {
        currentLandOffset = -landAmount;
    }

    void UpdateCameraHeight()
    {
        HandleHeadBob();

        float targetBaseHeight = isCrouching ? crouchCameraHeight : standCameraHeight;

        Vector3 localPos = cameraPivot.localPosition;
        float finalTargetY = targetBaseHeight + currentLandOffset;

        localPos.y = Mathf.Lerp(
            localPos.y,
            finalTargetY,
            Time.deltaTime * cameraSmoothSpeed
        );

        cameraPivot.localPosition = localPos;
    }

    // --- HÀM XỬ LÝ ZOOM ---
    void HandleZoom()
    {
        if (playerCam == null) return;

        // Input.GetMouseButton(1) là nút Chuột Phải
        float targetFOV = Input.GetMouseButton(1) ? zoomFOV : defaultFOV;

        // Thay đổi dần dần Field of View để tạo cảm giác Zoom mượt mà
        playerCam.fieldOfView = Mathf.Lerp(
            playerCam.fieldOfView,
            targetFOV,
            Time.deltaTime * zoomSmoothSpeed
        );
    }
}
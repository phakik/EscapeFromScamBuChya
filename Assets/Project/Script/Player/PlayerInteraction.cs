using UnityEngine;
using UnityEngine.UI;


public class PlayerInteraction : MonoBehaviour
{
    [Header("Settings")]

    public Transform cameraTransform;
    public float interactDistance = 3f;    // tầm với
    public KeyCode interactKey = KeyCode.E;

    private IInteractable currentTarget;
    private IInteractable lastTarget; //cache component cho current;
    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
        cameraTransform = this.GetComponentInChildren<Camera>().transform;
        if (cameraTransform == null)
        {
            Debug.LogWarning("ko tim thay camera");
        }

    }

    void Update()
    {
        HandleRaycast();
        HandleInteractInput();
    }

    void HandleRaycast()
    {
        // --- ĐOẠN CODE THÊM MỚI ---
        // Kiểm tra xem người chơi có đang bận giải đố không (dựa vào biến isPuzzling bạn đã làm trước đó)
        // Nếu gọi trực tiếp từ player thì dùng biến isPuzzling, hoặc lấy qua GameManager
        if (player.isPuzzling)
        {
            if (lastTarget != null)
            {
                // Gửi Event xóa text ngay lập tức khi vừa bước vào puzzle
                ObserverEventBus.Publish(new PromptUpdate("")); // (Hoặc new PromptUpdate() tùy cách bạn định nghĩa hàm)

                // Reset lại lastTarget để khi thoát puzzle, nó sẽ nhận diện lại máy tính và in ra lại chữ "Press E"
                lastTarget = null;
            }
            return; // Dừng luôn hàm tại đây, không bắn tia Raycast dư thừa khi đang giải đố
        }
        // -------------------------
        currentTarget = null;
        Ray ray = new(cameraTransform.position, cameraTransform.forward * 1.5f);


        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            currentTarget = hit.collider.GetComponentInParent<IInteractable>();
        }
        else
        {
            Debug.DrawLine(ray.origin, ray.origin + ray.direction * interactDistance, Color.red);
        }
        if (currentTarget != lastTarget)
        {
            if (currentTarget != null)
            {
                ObserverEventBus.Publish(
                    new PromptUpdate(
                        $"{interactKey} {currentTarget.GetPromptText()}"
                    )
                );
            }
            else
            {
                ObserverEventBus.Publish(new PromptUpdate());
            }

            lastTarget = currentTarget;
        }
    }

    void HandleInteractInput()
    {
        if (currentTarget == null)
            return;

        if (Input.GetKeyDown(interactKey))
        {
            player.animatorController.PlayAction(Player.PlayerState.Open);
            currentTarget.Interact(this.gameObject.transform);
        }
    }
}

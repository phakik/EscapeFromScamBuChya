using UnityEngine;

public class PickupInteractable : MonoBehaviour, IInteractable
{
    [Header("Item Settings")]
    public string itemType;   // ví dụ: "Key01" -> sẽ load Resources/ItemData/Key01

    private ItemData itemData;
    private bool isPickedUp = false;

    void Start()
    {
        if (string.IsNullOrWhiteSpace(itemType))
        {
            Debug.LogWarning($"PickupInteractable trên {name}: itemId chưa được set.");
            return;
        }

        // Load từ Resources/ItemData
        itemData = Resources.Load<ItemData>($"Items/{itemType}");
        if (itemData == null)
        {
            Debug.LogWarning($"PickupInteractable trên {name}: không tìm thấy ItemData với id='{itemType}' trong Resources/ItemData.");
        }
    }

    public void Interact(Transform pickuper)
    {
        if (isPickedUp) return;
        SoundManager.Instance.PlaySound2D("Pick Up");

        if (itemData == null)
        {
            Debug.LogWarning($"PickupInteractable trên {name}: itemData = null, không thể nhặt.");
            return;
        }

        if (Inventory.Instance == null)
        {
            Debug.LogError("PickupInteractable: Inventory.Instance = null.");
            return;
        }

        // Chỉ cần 1 dòng này là đủ để nhét đồ vào túi, UI tự update, và Cửa tự nhận diện được!
        Inventory.Instance.AddItem(itemData);

        isPickedUp = true;

        // Có thể thêm hiệu ứng / âm thanh ở đây

        this.gameObject.SetActive(false); // xóa object trong world sau khi nhặt
    }

    public string GetPromptText()
    {
        if (itemData != null)
            return $"Pick up {itemData.displayName}";

        if (!string.IsNullOrWhiteSpace(itemType))
            return $"Pick up {itemType}";

        return "Pick up";
    }
}
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("References")]
    public Transform slotContainer;   // parent để spawn slot
    public InventorySlotUI slotPrefab;     // prefab InventorySlot

    private ObjectPool<InventorySlotUI> slotPool;
    private readonly List<InventorySlotUI> activeSlots = new List<InventorySlotUI>();

    void Awake()
    {
        if (slotContainer == null)
        {
            Transform found = transform.Find("SlotContainer");
            if (found != null)
                slotContainer = found;
        }

        if (slotPrefab == null)
        {
            Debug.LogWarning("InventoryUI: slotPrefab chưa được set. Hãy kéo InventorySlot prefab vào.");
        }

        slotPool = new ObjectPool<InventorySlotUI>(slotPrefab, 5, slotContainer);
    }

    void OnEnable()
    {
        // Đăng ký lắng nghe event từ EventBus
        ObserverEventBus.Subscribe<ItemAddedEvent>(OnItemChanged);
        ObserverEventBus.Subscribe<ItemRemovedEvent>(OnItemChanged);

        // Lúc bật UI lên, refresh 1 lần từ state hiện tại
        Refresh();
    }

    void OnDisable()
    {
        // Huỷ đăng ký
        ObserverEventBus.Unsubscribe<ItemAddedEvent>(OnItemChanged);
        ObserverEventBus.Unsubscribe<ItemRemovedEvent>(OnItemChanged);
    }

    void OnItemChanged(ItemAddedEvent evt)
    {
        Refresh();
    }

    void OnItemChanged(ItemRemovedEvent evt)
    {
        Refresh();
    }

    void Refresh()
    {
        if (slotContainer == null || Inventory.Instance == null)
            return;

        // Trả tất cả slot đang dùng về pool
        foreach (var slot in activeSlots)
        {
            slotPool.Release(slot);
        }
        activeSlots.Clear();

        // 🔑 SỰ THAY ĐỔI ĐÁNG GIÁ NHẤT Ở ĐÂY: Dùng RegularItems thay vì Items
        // Nó sẽ tự động lọc bỏ những món có isKeyItem == true (Đèn pin, cục pin...)
        var items = Inventory.Instance.RegularItems;

        // Lấy slot từ pool & set data
        foreach (var item in items)
        {
            var slot = slotPool.Get();
            // Đảm bảo nó là con của slotContainer
            slot.transform.SetParent(slotContainer, false);
            var slotUI = slot.GetComponent<InventorySlotUI>();

            slotUI.icon.sprite = item.icon;
            slotUI.icon.enabled = (item.icon != null);

            slotUI.label.text = item.displayName;
            activeSlots.Add(slot);
        }
    }
}
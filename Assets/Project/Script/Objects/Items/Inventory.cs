using System.Collections.Generic;
using System.Linq; // 🔑 THÊM DÒNG NÀY ĐỂ DÙNG LINQ LỌC DANH SÁCH
using Unity.VisualScripting;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance { get; private set; }

    private readonly List<ItemData> items = new();

    // Cái này chứa TẤT CẢ mọi thứ (dùng cho logic check HasItem, Save/Load)
    public IReadOnlyList<ItemData> Items => items;

    // 🔑 THÊM DÒNG NÀY: Cái này chỉ chứa những đồ bình thường (Dùng cho UI vẽ lưới Slot)
    public List<ItemData> RegularItems => items.Where(i => !i.isKeyItem).ToList();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void AddItem(ItemData item)
    {
        if (item == null)
        {
            Debug.LogWarning("Inventory: cố thêm item null");
            return;
        }

        items.Add(item);
        Debug.Log($"Inventory: picked up {item.displayName} (id={item.id})");

        // 🔔 Publish event: Script Flashlight sẽ bắt được cái này
        ObserverEventBus.Publish(new ItemAddedEvent(item));
    }

    public bool RemoveItem(string id)
    {
        int index = items.FindIndex(i => i != null && i.id == id);
        if (index >= 0)
        {
            Debug.Log($"Inventory: removed {items[index].displayName} (id={id})");
            var removedItem = items[index];
            items.RemoveAt(index);
            ObserverEventBus.Publish(new ItemRemovedEvent(removedItem));
            return true;
        }
        return false;
    }

    public bool RemoveItem(ItemData data)
    {
        if (data == null) return false;
        return RemoveItem(data.id);
    }

    public bool HasItem(string id)
    {
        return items.Exists(i => i != null && i.id == id);
    }

    public void PrintAllItems()
    {
        Debug.Log("Inventory contents:");
        foreach (var i in items)
        {
            Debug.Log($"- {i.id} / {i.displayName} (IsKeyItem: {i.isKeyItem})");
        }
    }
}
using UnityEngine;

// Khi 1 item được thêm vào inventory
public readonly struct ItemAddedEvent
{
    public readonly ItemData item;

    public ItemAddedEvent(ItemData item)
    {
        this.item = item;
    }
}

// Khi 1 item bị xóa khỏi inventory (dùng chìa, consume item...)
public readonly struct ItemRemovedEvent
{
    public readonly ItemData item;

    public ItemRemovedEvent(ItemData item)
    {
        this.item = item;
    }
}

// Khi 1 cửa được mở khóa bằng chìa
public readonly struct DoorUnlockedEvent
{
    public readonly DoorInteractable door;
    public readonly ItemData key;

    public DoorUnlockedEvent(DoorInteractable door, ItemData key)
    {
        this.door = door;
        this.key = key;
    }
}

public readonly struct PlayerGotHit
{
    public readonly int HitCount;
    public PlayerGotHit(int Hitcount)
    {
        this.HitCount = Hitcount;
    }
}
public readonly struct PromptUpdate
{
    public readonly string promptText;
    public PromptUpdate(string promptText)
    {
        this.promptText = promptText;
    }
}
// Gửi event này khi muốn in thông báo quan trọng lên màn hình trong X giây
public struct PromptOverrideEvent
{
    public string message;
    public float duration;

    public PromptOverrideEvent(string msg, float dur)
    {
        message = msg;
        duration = dur;
    }
}
public struct PlayerHealthChange
{
    public int currentHealth;

    public PlayerHealthChange(int maxHits)
    {
        this.currentHealth = maxHits;
    }
}

public struct PlayerCaughtEvent
{
    public Transform EnemyTransform; // Gửi kèm Transform của con Bot để dùng cho Cutscene
    public PlayerCaughtEvent(Transform enemy)
    {
        EnemyTransform = enemy;
    }
}
public struct PlayerIncapacitatedEvent { }


using UnityEngine;

[CreateAssetMenu(menuName = "Data/Item")]
public class ItemData : ScriptableObject
{
    public string id;           // ví dụ: "Key01"
    public string displayName;  // ví dụ: "Basement Key"
    public Sprite icon;         // để dùng cho UI inventory sau này

    [Header("Lore & Story")]
    [TextArea(3, 10)]           // Sửa đổi ở đây: Khung nhập text sẽ hiển thị tối thiểu 3 dòng, tối đa 10 dòng trước khi có thanh cuộn
    public string loreText;     // ví dụ: "Một chiếc chìa khóa gỉ sét. Ai đó đã cố giấu nó dưới đáy bồn cầu..."

    [Header("UI Settings")]
    public bool isKeyItem = false;
}
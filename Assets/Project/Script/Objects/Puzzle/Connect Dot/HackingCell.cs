using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HackingCell : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler, IPointerExitHandler
{
    public Vector2Int coords;
    private HackingPuzzleManager manager;

    [Header("UI References")]
    [Tooltip("Kéo object chứa ảnh nền vào đây")]
    public Image bgImage;
    [Tooltip("Kéo object chứa icon Node vào đây")]
    public Image iconImage;

    private Outline outline;
    private RectTransform rectTransform;

    private Color pathBaseColor;
    private bool isGlowing = false;
    private bool isNode = false; // Biến đánh dấu xem ô này có phải là Node không

    public void Init(Vector2Int v, HackingPuzzleManager m)
    {
        coords = v;
        manager = m;
        // Bắt buộc add Outline vào chung Object với IconImage nếu muốn viền ôm sát Icon
        outline = iconImage.GetComponent<Outline>();
        if (outline != null) outline.enabled = false;
        rectTransform = GetComponent<RectTransform>();
    }

    public void SetScale()
    {
        rectTransform.localScale = Vector2.one;
    }

    public void SetCell(Color pathColor, Sprite iconSprite = null)
    {
        isNode = (iconSprite != null);

        if (isNode)
        {
            // 1. NẾU LÀ NODE
            bgImage.enabled = false; // TẮT hoàn toàn ảnh nền
            iconImage.gameObject.SetActive(true); // Hiện Icon
            iconImage.sprite = iconSprite;
            iconImage.color = Color.gray; // Node chưa nối cho màu hơi tối (Gray)
        }
        else
        {
            // 2. NẾU LÀ Ô TRỐNG / ĐƯỜNG DÂY
            bgImage.enabled = true; // BẬT ảnh nền (chứa sprite kim loại của bro)
            iconImage.gameObject.SetActive(false); // Tắt Icon

            pathBaseColor = pathColor;
            bgImage.color = pathBaseColor; // Tô màu xanh/đỏ hoặc màu xám gốc của ô trống
        }

        // Reset trạng thái
        transform.localScale = Vector3.one;
        if (outline != null) outline.enabled = false;
        isGlowing = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isGlowing)
        {
            transform.localScale = Vector3.one * 1.1f;
            if (isNode)
                iconImage.color = Color.Lerp(Color.gray, Color.white, 0.5f); // Nhá sáng nhẹ khi lướt chuột qua
            else
                bgImage.color = Color.Lerp(pathBaseColor, Color.white, 0.4f);
        }
        manager.OnCellEnter(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isGlowing)
        {
            transform.localScale = Vector3.one;
            if (isNode)
                iconImage.color = Color.gray; // Trả về màu tối khi chuột đi ra
            else
                bgImage.color = pathBaseColor;
        }
    }

    // --- HÀM TẠO ĐỘ SÁNG KHI THÀNH CÔNG ---
    public void SetGlow(Color pairColor)
    {
        isGlowing = true;
        transform.localScale = Vector3.one * 1.2f;

        // Bật Outline (Chỉ bật cho Node)
        if (outline != null && isNode)
        {
            outline.enabled = true;
            outline.effectColor = pairColor; // Viền Outline mang màu của đường dây (Xanh/Cam...)
            outline.effectDistance = new Vector2(2, -2);
        }

        if (isNode)
        {
            // Node đã nối thành công -> Đẩy từ Gray lên White cực sáng
            iconImage.color = Color.white;
        }
        else
        {
            // Đường dây -> Pha thêm màu trắng để rực rỡ hơn
            bgImage.color = Color.Lerp(pairColor, Color.white, 0.5f);
        }
    }

    public void OnPointerDown(PointerEventData eventData) => manager.OnCellDown(this);
    public void OnPointerUp(PointerEventData eventData) => manager.OnCellUp(this);
}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PipeTileUI : MonoBehaviour, IPointerClickHandler
{
    // Thứ tự mảng: 0: Trái, 1: Trên, 2: Phải, 3: Dưới
    public bool[] connectors = new bool[4];
    public bool isFixed = false;

    [HideInInspector] public Vector2Int gridPos;
    private Image tileImage;

    void Awake()
    {
        tileImage = GetComponent<Image>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        RotateTile(true);
    }

    public void RotateTile(bool shouldCheckWin)
    {
        if (isFixed) return;

        // Xoay hình ảnh 90 độ ngược chiều kim đồng hồ
        transform.Rotate(0, 0, 90);

        // Xoay logic mảng connectors theo cùng chiều (Shift Left)
        // 0:Trái, 1:Trên, 2:Phải, 3:Dưới -> Xoay 90 CCW: Trái biến thành Dưới
        bool first = connectors[0];
        for (int i = 0; i < 3; i++)
        {
            connectors[i] = connectors[i + 1];
        }
        connectors[3] = first;

        if (shouldCheckWin) PipePuzzleManager.Instance.CheckWin();
    }

    public void SetColor(Color color)
    {
        if (tileImage != null) tileImage.color = color;
    }
}
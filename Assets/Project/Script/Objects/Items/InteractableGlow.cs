using UnityEngine;

public class InteractableGlow : MonoBehaviour
{
    private Material mat;

    // [ColorUsage(true, true)] giúp hiện bảng màu HDR (có Intensity) trong Inspector
    [ColorUsage(true, true)]
    public Color glowColor = Color.yellow * 2f;

    private Color defaultColor;

    void Start()
    {
        // Lấy Material của vật thể này
        mat = GetComponent<Renderer>().material;

        // Kích hoạt tính năng Emission cho Material
        mat.EnableKeyword("_EMISSION");

        // Lưu lại màu Emission mặc định (thường là màu đen/tối đen)
        defaultColor = mat.GetColor("_EmissionColor");
    }

    // Khi chuột chỉ vào vật thể
    void OnMouseEnter()
    {
        mat.SetColor("_EmissionColor", glowColor);
    }

    // Khi chuột rời khỏi vật thể
    void OnMouseExit()
    {
        mat.SetColor("_EmissionColor", defaultColor);
    }
}
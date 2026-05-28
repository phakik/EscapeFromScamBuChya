using UnityEngine;
using TMPro; // Bắt buộc phải có thư viện này

public class PhoneInteractable : PuzzleInteractable
{
    [Header("Phone Settings")]
    [SerializeField] private string promptMessage = "Press E to read phone";

    // 🔑 KHAI BÁO BẰNG CHỮ NÀY, KHÔNG CÓ CHỮ "UGUI" Ở CUỐI
    [SerializeField] private TextMeshPro phoneScreenText;

    [TextArea(3, 10)] // Tạo ô nhập text to to trong Inspector cho dễ gõ
    [SerializeField] private string messageToDisplay;

    public override string GetPromptText()
    {
        if (isActive) return "";
        return promptMessage;
    }

    protected override void Init()
    {
        base.Init();
        // Set sẵn text hiển thị lúc mới vào game (nếu muốn)
        if (phoneScreenText != null)
        {
            phoneScreenText.text = messageToDisplay;
        }
    }

    protected override void EnterPuzzle()
    {
        base.EnterPuzzle();
        // Thêm âm thanh vọc vạch điện thoại ở đây
    }

    private void Update()
    {
        if (isActive)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                ExitPuzzle();
            }
        }
    }
}
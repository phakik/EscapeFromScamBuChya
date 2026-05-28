using UnityEngine;
using TMPro;

public class ComputerTerminalScript : PuzzleInteractable
{
    [Header("Password Settings")]
    [SerializeField] private string correctPassword;
    [SerializeField] private int maxLength = 10;

    private string currentInput = "";

    // THÊM CỜ NÀY ĐỂ CHẶN PHÍM 'E'
    private bool skipFirstFrame = false;

    [Header("UI References")]
    [SerializeField] private TMP_Text displayText;
    [SerializeField] private GameObject bossFilePanel;

    protected override void Init()
    {
        if (displayText == null)
        {
            Debug.LogError("Display TMP not assigned!");
        }
        ResetInput();
    }

    // GHI ĐÈ HÀM NÀY TỪ LỚP CHA
    protected override void EnterPuzzle()
    {
        base.EnterPuzzle(); // Vẫn gọi logic khóa chuột, đổi cam của lớp cha
        ResetInput();       // Xóa sạch chữ lỡ gõ sai từ lần chơi trước
        skipFirstFrame = true; // Bật cờ chặn phím
    }

    void Update()
    {
        if (!isActive) return;

        // NẾU VỪA MỚI VÀO PUZZLE -> BỎ QUA 1 FRAME RỒI TẮT CỜ
        if (skipFirstFrame)
        {
            skipFirstFrame = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            ExitPuzzle();
            return;
        }

        HandleKeyboardInput();
    }

    void HandleKeyboardInput()
    {
        foreach (char c in Input.inputString)
        {
            if (c == '\b')
            {
                if (currentInput.Length > 0)
                {
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
                    UpdateDisplay();
                }
            }
            else if (c == '\n' || c == '\r')
            {
                TrySubmit();
            }
            else
            {
                if (currentInput.Length < maxLength)
                {
                    currentInput += c;
                    UpdateDisplay();
                }
            }
        }
    }

    void TrySubmit()
    {
        if (currentInput.ToLower() == correctPassword.ToLower())
        {
            Solve();
        }
        else
        {
            Fail();
        }
    }

    void ResetInput()
    {
        currentInput = "";
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (displayText == null) return;
        displayText.text = "Password: " + currentInput + "_";
    }

    void Solve()
    {
        Debug.Log("PASSWORD CORRECT - OPENING BOSS FILE");

        if (bossFilePanel != null)
        {
            bossFilePanel.SetActive(true);
            displayText.enabled = false;
        }
    }

    void Fail()
    {
        Debug.Log("WRONG PASSWORD");

        if (displayText != null)
        {
            displayText.text = "ERROR";
        }

        Invoke(nameof(ResetInput), 1f);
    }
}
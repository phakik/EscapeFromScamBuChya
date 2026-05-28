using UnityEngine;
using TMPro;

public class LaserTerminalScript : PuzzleInteractable
{
    [Header("Password Settings")]
    [SerializeField] private string correctPassword;
    [SerializeField] private int maxLength = 10;

    [Header("Laser Setup")]
    [SerializeField] private GameObject laserGrid; // 🔑 Kéo GameObject mấy tia Laser vào đây
    [SerializeField] private TMP_Text displayText;

    [Header("Required Item")]
    [SerializeField] private ItemData requiredUSB; // 🔑 Kéo ItemData (Ví dụ: Infected USB) vào đây

    private string currentInput = "";
    private bool skipFirstFrame = false;

    // === 2 CỜ MỚI CHO LOGIC LASER ===
    private bool isPasswordSolved = false;
    private bool isLaserDisabled = false;

    protected override void Init()
    {
        if (displayText == null)
        {
            Debug.LogError("Display TMP not assigned!");
        }
        ResetInput();
    }

    protected override void EnterPuzzle()
    {
        base.EnterPuzzle();

        // Reset sạch sẽ mọi thứ khi bắt đầu tương tác
        ResetInput();
        isPasswordSolved = false;
        isLaserDisabled = false;
        skipFirstFrame = true;
        if (displayText != null) displayText.color = Color.white;
    }

    void Update()
    {
        if (!isActive) return;

        if (skipFirstFrame)
        {
            skipFirstFrame = false;
            return;
        }

        // Bấm Q để thoát bất cứ lúc nào
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ExitPuzzle();
            return;
        }

        // ==========================================
        // GIAI ĐOẠN 1: CHƯA GIẢI PASS -> Gõ phím bình thường
        // ==========================================
        if (!isPasswordSolved)
        {
            HandleKeyboardInput();
        }
        // ==========================================
        // GIAI ĐOẠN 2: ĐÃ GIẢI PASS & CHƯA TẮT LASER -> Chờ bấm E nhét USB
        // ==========================================
        else if (isPasswordSolved && !isLaserDisabled)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                TryInsertUSB();
            }
        }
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
        Debug.Log("PASSWORD CORRECT - WAITING FOR USB");
        isPasswordSolved = true;

        RestorePromptText(); // Gọi hàm hiển thị giao diện chờ nhét USB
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

    // ==============================================================
    // LOGIC CHECK INVENTORY & TẮT LASER
    // ==============================================================

    void TryInsertUSB()
    {
        // Kiểm tra xem người chơi có USB trong người không
        if (requiredUSB != null && Inventory.Instance != null && Inventory.Instance.HasItem(requiredUSB.id))
        {
            // CÓ USB -> Tắt Laser
            DisableLaser();
        }
        else
        {
            // KHÔNG CÓ USB -> Báo lỗi
            ShowMissingItemError();
        }
    }

    void ShowMissingItemError()
    {
        if (displayText != null)
        {
            string usbName = requiredUSB != null ? requiredUSB.displayName : "Device";
            // Báo lỗi bằng màu vàng để phân biệt với màu đỏ mặc định
            displayText.text = $"SYSTEM ACCESSED\nDISABLE LASER GRID: NO\n<color=yellow>ERROR: [{usbName}] NOT FOUND IN INVENTORY</color>";

            // Hủy các lệnh khôi phục cũ (nếu player spam nút E) rồi đếm ngược 2s trả lại dòng chữ ban đầu
            CancelInvoke(nameof(RestorePromptText));
            Invoke(nameof(RestorePromptText), 2f);
        }
    }

    void RestorePromptText()
    {
        if (!isLaserDisabled && displayText != null)
        {
            string usbName = requiredUSB != null ? requiredUSB.displayName : "Device";
            displayText.text = $"SYSTEM ACCESSED\nDISABLE LASER GRID: NO\n[Press E to insert {usbName}]";
            displayText.color = Color.red;
        }
    }

    void DisableLaser()
    {
        Debug.Log("USB INSERTED - LASER DISABLED!");
        isLaserDisabled = true;

        // 1. Tắt GameObject chứa lưới Laser
        if (laserGrid != null)
        {
            laserGrid.SetActive(false);
            // Có thể thêm Sound sập nguồn ở đây
        }

        // 2. Cập nhật dòng chữ thành YES (Màu xanh an toàn)
        if (displayText != null)
        {
            displayText.text = "SYSTEM ACCESSED\nDISABLE LASER GRID: YES\n[System Override Successful]";
            displayText.color = Color.green;
        }

        // Tùy chọn: Xóa USB khỏi túi đồ sau khi dùng (Mở comment dòng dưới nếu muốn)
        // Inventory.Instance.RemoveItem(requiredUSB.id);

        // 3. Tự động hất người chơi ra khỏi màn hình máy tính sau 1.5 giây
        Invoke(nameof(ExitPuzzle), 1.5f);
    }
}
using UnityEngine;
using TMPro;

public class HackingTerminalInteractable : PuzzleInteractable
{
    [Header("Terminal Items (Kéo thả ItemData)")]
    [Tooltip("Kéo ItemData của món đồ thứ 1 (VD: USB) vào đây")]
    public ItemData item1Data;
    [Tooltip("Kéo ItemData của món đồ thứ 2 (VD: HardDrive) vào đây")]
    public ItemData item2Data;

    [Header("Kết quả sau khi Hack")]
    [Tooltip("Kéo file ItemData của con Virus vào đây")]
    public ItemData resultItemData;

    [Header("Terminal UI Texts")]
    public TextMeshProUGUI item1StatusText;
    public TextMeshProUGUI item2StatusText;
    public TextMeshProUGUI promptText;
    public TextMeshProUGUI mainStatusText;

    [Header("Puzzle Reference")]
    public GameObject hackingGridUI;

    private bool isItem1Inserted = false;
    private bool isItem2Inserted = false;
    private bool isPuzzleStarted = false;
    private bool isHackSuccessful = false;

    // Biến lưu trữ ItemData đang được yêu cầu để đút vào
    private ItemData currentRequiredItem = null;
    private bool canInsertCurrentItem = false;

    protected override void Init()
    {
        base.Init();
        if (hackingGridUI != null) hackingGridUI.SetActive(false);
        if (mainStatusText != null) mainStatusText.text = "";
    }

    protected override void EnterPuzzle()
    {
        base.EnterPuzzle();
        EvaluateTerminalState();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ExitPuzzle();
        }
        if (!isActive || isHackSuccessful || isPuzzleStarted) return;

        bool bothInserted = isItem1Inserted && isItem2Inserted;
        // ESC để thoát


        if (!bothInserted)
        {
            if (canInsertCurrentItem && Input.GetKeyDown(KeyCode.E))
            {
                InsertItem(currentRequiredItem);
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                StartHackingPuzzle();
            }
        }
    }

    void EvaluateTerminalState()
    {
        if (isHackSuccessful) return;

        bool bothInserted = isItem1Inserted && isItem2Inserted;
        canInsertCurrentItem = false;
        currentRequiredItem = null;

        if (!bothInserted)
        {
            // Kiểm tra item 1
            if (!isItem1Inserted && item1Data != null && PlayerHasItem(item1Data.id))
            {
                currentRequiredItem = item1Data;
                canInsertCurrentItem = true;
            }
            // Kiểm tra item 2
            else if (!isItem2Inserted && item2Data != null && PlayerHasItem(item2Data.id))
            {
                currentRequiredItem = item2Data;
                canInsertCurrentItem = true;
            }

            if (canInsertCurrentItem && currentRequiredItem != null)
                promptText.text = $"Press E to put in {currentRequiredItem.displayName}";
            else
                promptText.text = "Missing required storage devices...";
        }
        else
        {
            promptText.text = "Press ENTER to start create virus";
        }

        UpdateScreenUI();
    }

    void InsertItem(ItemData itemDataToInsert)
    {
        if (itemDataToInsert == null) return;

        // Xóa đồ khỏi Inventory thực tế
        RemoveItemFromInventory(itemDataToInsert.id);

        if (item1Data != null && itemDataToInsert.id == item1Data.id) isItem1Inserted = true;
        if (item2Data != null && itemDataToInsert.id == item2Data.id) isItem2Inserted = true;

        EvaluateTerminalState();
    }

    void StartHackingPuzzle()
    {
        isPuzzleStarted = true;
        promptText.text = "Connect the Nodes:";
        promptText.transform.localPosition = new Vector3(-81, 78, 0);
        if (hackingGridUI != null) hackingGridUI.SetActive(true);
    }

    public void OnHackSuccess()
    {
        isHackSuccessful = true;
        if (hackingGridUI != null) hackingGridUI.SetActive(false);

        if (mainStatusText != null)
        {
            mainStatusText.text = "SUCCESSFUL";
            mainStatusText.color = Color.green;
        }

        string resultName = resultItemData != null ? resultItemData.displayName : "VIRUS";
        promptText.text = $"[{resultName}] CREATED. PRESS Q TO EXIT.";
        promptText.transform.localPosition = new Vector3(0, -20, 0);
        item1StatusText.text = "";
        item2StatusText.text = "";


        AddItemToInventory(resultItemData);
    }

    void UpdateScreenUI()
    {
        // Tự động lấy displayName từ ScriptableObject để hiển thị lên màn hình
        string name1 = item1Data != null ? item1Data.displayName : "Item 1";
        string name2 = item2Data != null ? item2Data.displayName : "Item 2";

        if (item1StatusText != null)
            item1StatusText.text = $"{name1} inserted: {(isItem1Inserted ? "<color=green>YES</color>" : "<color=red>NO</color>")}";

        if (item2StatusText != null)
            item2StatusText.text = $"{name2} inserted: {(isItem2Inserted ? "<color=green>YES</color>" : "<color=red>NO</color>")}";
    }

    // ==============================================================
    // KẾT NỐI INVENTORY
    // ==============================================================

    bool PlayerHasItem(string id)
    {
        if (Inventory.Instance == null) return false;
        return Inventory.Instance.HasItem(id);
    }

    void RemoveItemFromInventory(string id)
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.RemoveItem(id);
        }
    }

    void AddItemToInventory(ItemData data)
    {
        if (Inventory.Instance != null && data != null)
        {
            Inventory.Instance.AddItem(data);
        }
        else if (data == null)
        {
            Debug.LogWarning("Chưa gán resultItemData cho Terminal!");
        }
    }
}
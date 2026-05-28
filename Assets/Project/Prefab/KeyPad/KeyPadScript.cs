using System;
using System.Linq;
using UnityEngine;
using TMPro;
using System.Collections;

public class KeyPadScript : PuzzleInteractable
{
    [Header("Code")]
    [SerializeField] private string correctCode;
    [SerializeField] private int maxLength = 5;

    private string currentInput = "";

    [Header("Refs")]
    [SerializeField] private TextMeshPro displayText;
    [SerializeField] private GameObject door;
    public DoorInteractable hallDoor;


    private Camera cam;

    void Awake()
    {
        cam = puzzleCamera;
    }
    protected override void Start()
    {
        if (displayText == null)
        {
            Debug.LogError("Display TMP not assigned!");
        }

        ResetInput();
    }

    void Update()
    {
        if (!isActive) return;

        HandleClick();

        // ESC để thoát
        if (Input.GetKeyDown(KeyCode.Q))
        {
            ExitPuzzle();
        }
    }

    void HandleClick()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, 10))
            return;

        var number = hit.transform.GetComponent<Number>();

        if (number != null)
        {
            PressNumber(number.number);
            return;
        }

        // optional: nút Enter / Clear
        if (hit.transform.CompareTag("Enter"))
        {
            TrySubmit();
        }
        else if (hit.transform.CompareTag("Clear"))
        {
            ResetInput();
        }
    }

    // ================= INPUT =================

    void PressNumber(int num)
    {
        if (currentInput.Length >= maxLength)
            return;

        currentInput += num.ToString();

        UpdateDisplay();


        // auto submit nếu đủ length
        if (currentInput.Length == maxLength)
        {
            TrySubmit();
        }
    }

    void TrySubmit()
    {
        if (currentInput == correctCode)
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

        // hiển thị kiểu **** hoặc số thật tùy bạn
        displayText.text = currentInput;
    }

    // ================= RESULT =================

    void Solve()
    {
        ObserverEventBus.Publish(new PromptOverrideEvent("DOOR UNLOCKED", 2f));
        

        if (door != null)
        {
            Quaternion targetRot =
                door.transform.localRotation *
                Quaternion.Euler(0, 0, -90);
            if (door.GetComponent<DoorInteractable>())
            {
                hallDoor = door.GetComponent<DoorInteractable>();
                hallDoor.isLocked = false;
                ExitPuzzle();
                return;
            }
            StartCoroutine(RotateDoorCoroutine(targetRot, 50f));
        }

        ExitPuzzle();
    }
    public IEnumerator RotateDoorCoroutine(Quaternion targetRot, float speed)
    {
        while (Quaternion.Angle(door.transform.localRotation, targetRot) > 0.1f)
        {
            door.transform.localRotation = Quaternion.RotateTowards(
                door.transform.localRotation,
                targetRot,
                speed * Time.deltaTime
            );

            yield return null;
        }

        // snap về chính xác
        door.transform.localRotation = targetRot;
    }
    void Fail()
    {
        displayText.text = "FAIL";
        Invoke(nameof(ResetInput),1f);
    }


}
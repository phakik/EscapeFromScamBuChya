using UnityEngine;

public abstract class PuzzleInteractable : MonoBehaviour, IInteractable
{
    [Header("Puzzle Setup")]
    public Camera puzzleCamera;
    public Player playerController;
    public GameObject puzzleUI;

    protected bool isActive = false;

    protected virtual void Start()
    {
        playerController = GameManager.Instance.player;
        Init();
    }

    protected virtual void Init() { }

    public virtual void Interact(Transform interacter)
    {
        if (isActive) return;
        EnterPuzzle();
    }

    public virtual string GetPromptText()
    {
        if (isActive) return "";
        return "Press E to interact";
    }

    protected virtual void EnterPuzzle()
    {
        isActive = true;
        playerController.isPuzzling = true;

        // Vô hiệu hóa Player
        playerController.playerCam.enabled = false;
        playerController.animatorController.gameObject.SetActive(false);
        playerController.playerCanvas.enabled = false;

        // Bật Puzzle
        if (puzzleCamera) puzzleCamera.gameObject.SetActive(true);
        if (puzzleUI) puzzleUI.SetActive(true);

        // Mở khóa chuột để bấm linh tinh trong bàn giải đố
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public virtual void ExitPuzzle()
    {
        isActive = false;
        playerController.isPuzzling = false;

        // Trả lại Player
        playerController.playerCam.enabled = true;
        playerController.animatorController.gameObject.SetActive(true);
        playerController.playerCanvas.enabled = true;

        // Tắt Puzzle
        if (puzzleCamera) puzzleCamera.gameObject.SetActive(false);
        if (puzzleUI) puzzleUI.SetActive(false);

        // Khóa chuột lại để đi tiếp
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
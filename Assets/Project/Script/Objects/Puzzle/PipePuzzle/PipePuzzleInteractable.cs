using UnityEngine;

public class PipePuzzleInteractable : PuzzleInteractable
{
    // Singleton để UI Manager có thể gọi ngược lại hàm Exit
    public static PipePuzzleInteractable Instance;
    public DoorInteractable door;

    protected override void Init()
    {
        Instance = this;
        base.Init();
    }

    void Update()
    {
        // BỨC TƯỜNG THÉP: Nếu Game đang Pause, cấm mọi tương tác (chống lỗi bấm Q vô tình tắt puzzle)
        if (GameManager.Instance.CurrentState == GameManager.GameState.Paused)
            return;
        // Kiểm tra nếu đang ở trong chế độ Puzzle (biến isActive thường có sẵn ở class cha)
        // và người chơi bấm phím Q
        if (isActive && Input.GetKeyDown(KeyCode.Q))
        {
            ExitPuzzle();
        }
    }
    // Nếu bạn muốn mỗi lần mở ra là một màn chơi mới, 
    // hãy gọi hàm Generate của LevelGenerator ở đây
    protected override void EnterPuzzle()
    {
        base.EnterPuzzle();
        // PipeLevelGenerator.Instance.GenerateSolvableLevel(); // (Nếu cần)
    }
    public void UnlockOnSovled()
    {
        door.isLocked = false;
    }
}
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        GameOver,
        Paused
    }
    public GameState CurrentState;
    public string mainMenu;
    public string gamePlay;
    public string gameOver;
    public bool isVictory;

    [Header("Anti-Lag Cache")]
    // Cái két sắt này sẽ giữ chặt mọi Scriptable Object, không cho Unity tự ý quét rác
    private Object[] cachedItems;

    public static GameManager Instance { get; private set; }

    // Tự động tìm Player đang có mặt trong Scene hiện tại mỗi khi có ai đó gọi đến
    public Player player
    {
        get { return FindAnyObjectByType<Player>(); }
    }


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        CurrentState = GameState.Playing;
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // --- ĐOẠN CODE DIỆT LAG ---
        // Ép Unity nạp toàn bộ đồ đạc lên RAM ngay khi GameManager vừa ra đời
        cachedItems = Resources.LoadAll("Items");
        Debug.Log($"[GameManager] Báo cáo: Đã khóa chặt {cachedItems.Length} vật phẩm vào RAM!");
    }

    public void SetState(GameState state)
    {
        CurrentState = state;
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenu);
    }

    public void LoadGamePlay()
    {
        SceneManager.LoadScene(gamePlay);
    }

    public void LoadGameOver()
    {
        SceneManager.LoadScene(gameOver);
    }

    // 1. Khi Cửa Cuối Cùng mở (Thắng)
    public void HandleGameCompleted()
    {
        Debug.Log("GameManager: Đã nhận tín hiệu phá đảo!");
        isVictory = true; // Đánh dấu là Thắng
        LoadEndScene();
    }

    // 2. Khi Player ngỏm (Thua)
    public void EnterGameOver()
    {
        isVictory = false; // Đánh dấu là Thua
        LoadEndScene();
    }

    // 3. Hàm dùng chung để dọn dẹp và chuyển Scene
    private void LoadEndScene()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Dùng biến string gameOver của bro thay vì hardcode tên Scene
        SceneManager.LoadScene(gameOver);
    }

}
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject pauseMenuPanel;

    private bool isPaused = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Chặn không cho Pause nếu Player đã chết hoặc Game Over
        if (GameManager.Instance.CurrentState == GameManager.GameState.GameOver)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
        GameManager.Instance.SetState(GameManager.GameState.Playing);

        Player player = GameManager.Instance.player;
        if (player != null && player.isPuzzling)
        {
            // Trả lại hiện trường giải đố: Tắt Canvas chính, giam chuột ở chế độ tự do
            player.playerCanvas.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Trả lại hiện trường đi dạo: Khóa chuột vào giữa màn hình
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void PauseGame()
    {
        Player player = GameManager.Instance.player;
        if (player != null && player.isPuzzling)
        {
            // Mượn tạm Canvas: Bật lên để Menu Pause có chỗ hiển thị
            player.playerCanvas.enabled = true;
        }

        pauseMenuPanel.SetActive(true);
        isPaused = true;
        Time.timeScale = 0f;
        GameManager.Instance.SetState(GameManager.GameState.Paused);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        GameManager.Instance.SetState(GameManager.GameState.Playing);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Tận dụng biến mainMenu bro đã khai báo trong GameManager
        SceneManager.LoadScene(GameManager.Instance.mainMenu);
    }
}
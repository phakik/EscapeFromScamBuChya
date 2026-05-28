using UnityEngine;
using UnityEngine.SceneManagement; // Cần thiết để chuyển Scene

public class MainMenuUI : MonoBehaviour
{
    [Header("Cấu hình Scene")]
    [Tooltip("Tên của Scene Gameplay bro muốn load khi bấm Play")]
    public string gameplaySceneName = "GameplayScene";

    [Header("UI Panels")]
    [Tooltip("Kéo cái Panel Setting vào đây (nếu có)")]
    public GameObject settingPanel;

    private void Start()
    {
        // Đảm bảo chuột hiện lên và di chuyển được khi ở Main Menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Ẩn panel Setting lúc mới vào
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }
    }

    // --- HÀM CHO NÚT PLAY ---
    public void OnClick_Play()
    {
        Debug.Log("Đang load vào game...");
        // Load Scene dựa trên tên
        SceneManager.LoadScene(gameplaySceneName);
    }

    // --- HÀM CHO NÚT SETTING ---
    public void OnClick_Setting()
    {
        Debug.Log("Mở bảng Setting");
        if (settingPanel != null)
        {
            settingPanel.SetActive(true);
            // Sau này bro có thể thêm animation hoặc CanvasGroup mờ dần ở đây
        }
    }

    // (Tùy chọn) Hàm để đóng Setting
    public void CloseSetting()
    {
        if (settingPanel != null)
        {
            settingPanel.SetActive(false);
        }
    }

    // --- HÀM CHO NÚT EXIT ---
    public void OnClick_Exit()
    {
        Debug.Log("Thoát game!");

        // Thoát game khi đã Build ra file .exe
        Application.Quit();

        // Đoạn code này giúp tắt chế độ Play khi bro đang test trực tiếp trong Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelLoader : MonoBehaviour
{
    [Header("UI References")]
    public GameObject loadingScreen;
    public Slider slider;
    public TextMeshProUGUI progressText;

    // Gắn hàm này vào cái nút "Play" ở Main Menu
    public void LoadGameScene(string sceneName)
    {
        StartCoroutine(LoadAsynchronously(sceneName));
    }

    private IEnumerator LoadAsynchronously(string sceneName)
    {
        loadingScreen.SetActive(true);
        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // 1. CÚ LỪA SỐ 1: Cấm Unity tự động chuyển Scene khi load xong data (0.9)
        operation.allowSceneActivation = false;

        // Biến này để lưu tiến độ "ảo" hiển thị trên UI
        float currentProgress = 0f;

        // 2. Vòng lặp chạy cho đến khi thanh UI đầy 100%
        while (currentProgress < 1f)
        {
            // Lấy tiến độ thật của Unity (thường nhảy vọt rất nhanh lên 1)
            float targetProgress = Mathf.Clamp01(operation.progress / 0.9f);

            // Số 2f ở cuối là tốc độ trượt. Bro thích nó chạy nhanh hay chậm thì chỉnh số này (2f là mất khoảng nửa giây)
            currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, 2f * Time.deltaTime);

            // Cập nhật UI liên tục
            slider.value = currentProgress;
            progressText.text = Mathf.RoundToInt(currentProgress * 100f) + "%";

            // 4. Nếu thanh UI đã chạy chạm mốc 100% VÀ Unity cũng đã load data xong
            if (currentProgress >= 1f && operation.progress >= 0.9f)
            {
                // Mở khóa cho phép Unity đá người chơi sang Scene mới
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
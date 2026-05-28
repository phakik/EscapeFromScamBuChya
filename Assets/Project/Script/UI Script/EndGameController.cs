using UnityEngine;
using TMPro; // Để dùng TextMeshPro
using UnityEngine.SceneManagement;

public class EndGameController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI resultText; // Kéo thả cái Text ở giữa màn hình vào đây

    void Start()
    {
        // Kiểm tra xem GameManager có mang thư tới không
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.isVictory)
            {
                resultText.text = "YOU WIN!";
                resultText.color = Color.green; // Đổi màu xanh cho ngầu
            }
            else
            {
                resultText.text = "YOU LOSE!";
                resultText.color = Color.red; // Đổi màu đỏ máu me
            }
        }
        else
        {
            // Đề phòng trường hợp bro test thẳng Scene này mà không chơi từ đầu
            resultText.text = "NO DATA";
        }
    }

    // Gắn hàm này vào sự kiện OnClick() của cái nút Main Menu
    public void GoToMainMenu()
    {
        // BƯỚC DỌN RÁC QUAN TRỌNG:
        // Phải "giết" GameManager cũ đi. Nếu không, khi chơi lại vòng mới, 
        // Game sẽ dính một đống rác dữ liệu từ vòng chơi trước (lỗi reference, kẹt state...)
        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }

        // Về lại màn hình chính
        SceneManager.LoadScene("MainMenu");
    }
}
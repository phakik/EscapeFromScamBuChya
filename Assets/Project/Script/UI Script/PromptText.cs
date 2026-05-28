using TMPro;
using UnityEngine;
using System.Collections; // Cần cho Coroutine

[RequireComponent(typeof(TextMeshProUGUI))]
public class PromptText : MonoBehaviour
{
    TextMeshProUGUI text;

    // Biến để quản lý trạng thái ghi đè
    private bool isOverriding = false;
    private Coroutine overrideCoroutine;
    private string lastNormalText = "";

    void Awake() // Dùng Awake thay vì Start để gán text an toàn hơn
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        ObserverEventBus.Subscribe<PromptUpdate>(OnUpdatePromptText);
        ObserverEventBus.Subscribe<PromptOverrideEvent>(OnOverridePrompt); // Lắng nghe Event ghi đè
    }

    private void OnDisable()
    {
        ObserverEventBus.Unsubscribe<PromptUpdate>(OnUpdatePromptText);
        ObserverEventBus.Unsubscribe<PromptOverrideEvent>(OnOverridePrompt);
    }

    private void OnUpdatePromptText(PromptUpdate _event)
    {
        // Luôn ghi nhớ dòng chữ bình thường gần nhất (ví dụ: "Press E")
        lastNormalText = _event.promptText;

        // Nếu màn hình ĐANG bận hiện thông báo báo lỗi/thắng game -> KHÔNG CẬP NHẬT chữ thường
        if (isOverriding) return;

        text.text = lastNormalText;
    }

    private void OnOverridePrompt(PromptOverrideEvent _event)
    {
        // Nếu đang hiện 1 thông báo trước đó chưa xong, ngắt nó đi để hiện cái mới
        if (overrideCoroutine != null) StopCoroutine(overrideCoroutine);

        overrideCoroutine = StartCoroutine(ShowOverrideRoutine(_event.message, _event.duration));
    }

    private IEnumerator ShowOverrideRoutine(string message, float duration)
    {
        isOverriding = true;
        text.text = message; // In chữ quan trọng lên ("PUZZLE SOLVED!")

        yield return new WaitForSeconds(duration); // Đợi vài giây...

        isOverriding = false;
        text.text = lastNormalText; // Hết giờ, trả lại dòng chữ bình thường cũ
    }
}
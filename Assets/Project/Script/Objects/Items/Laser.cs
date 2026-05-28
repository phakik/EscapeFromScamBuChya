using UnityEngine;
using UnityEngine.Events;
using static UnityEngine.GraphicsBuffer;

public class Laser : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float laserDistance = 8f; // Chiều dài tối đa của tia laser
    [SerializeField] private LayerMask ignoreMask;     // Bỏ qua các vật thể không muốn quét trúng
    [SerializeField] private UnityEvent OnHitTarget;   // Sự kiện kích hoạt khi bắn trúng mục tiêu

    private void Start()
    {
        // Khởi tạo LineRenderer luôn có 2 điểm (Điểm 0 là gốc, Điểm 1 là ngọn)
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
    }

    private void Update()
    {
        // Tạo tia quét tàng hình bắn từ vị trí object về phía trước (trục Z)
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Bắn tia quét tàng hình ra (Dấu ~ trước ignoreMask nghĩa là quét tất cả NGOẠI TRỪ mask đó)
        if (Physics.Raycast(ray, out hit, laserDistance, ~ignoreMask))
        {
            // TRƯỜNG HỢP 1: TIA QUÉT CHẠM VÀO VẬT THỂ
            lineRenderer.SetPosition(0, transform.position); // Cố định gốc laser tại súng
            lineRenderer.SetPosition(1, hit.point);          // Kéo ngọn laser đến đúng điểm chạm tường

            // Kiểm tra xem vật bị chạm có gắn script "Target" không
            if (hit.collider.TryGetComponent(out Target target))
            {
                target.Hit();          // Kích hoạt hàm báo trúng đạn bên script Target
                OnHitTarget?.Invoke(); // Kích hoạt Event (nếu có thiết lập trong Inspector)
            }
        }
        else
        {
            // TRƯỜNG HỢP 2: KHÔNG CHẠM GÌ CẢ
            lineRenderer.SetPosition(0, transform.position);
            // Kéo dài tia laser đến mức tối đa
            lineRenderer.SetPosition(1, transform.position + transform.forward * laserDistance);
        }
    }
}
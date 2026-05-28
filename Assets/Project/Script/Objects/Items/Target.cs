using UnityEngine;

public class Target : MonoBehaviour
{
    // Hàm này sẽ tự động được gọi bởi Laser khi tia sáng quét qua
    public void Hit()
    {
        Debug.Log("Laser đã quét trúng: " + gameObject.name);
        // Bro có thể thêm code trừ máu nhân vật, làm cháy nổ, hoặc mở cửa ở đây!
    }
}
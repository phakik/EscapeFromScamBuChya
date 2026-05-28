using System.Collections;
using UnityEngine;

public class SlidingDoor : DoorInteractable
{
    [Header("Sliding Door Settings")]
    [Tooltip("Gắn cánh cửa chính vào đây")]
    public Transform primaryDoor;

    [Tooltip("Gắn cánh cửa phụ (nếu có 2 cánh). Cánh phụ sẽ trượt NGƯỢC HƯỚNG cánh chính.")]
    public Transform secondaryDoor;

    [Tooltip("Trượt đi bao xa và theo trục nào? (VD: X=1.5 là trượt sang phải, Z=0.5 là kéo ra trước)")]
    public Vector3 slideOffset = new Vector3(1f, 0f, 0f);


    private Vector3 primaryClosedPos;
    private Vector3 secondaryClosedPos;

    protected override void Start()
    {
        base.Start(); // Gọi Start của lớp cha để setup NavMesh

        // Lưu lại vị trí đóng ban đầu của các cánh cửa
        if (primaryDoor != null)
            primaryClosedPos = primaryDoor.localPosition;

        if (secondaryDoor != null)
            secondaryClosedPos = secondaryDoor.localPosition;
    }

    // NẾU ĐÂY LÀ CỬA TỦ/NGĂN KÉO: Giữ nguyên hàm này để tắt nối NavMesh (Bot không đi qua tủ).
    // NẾU ĐÂY LÀ CỬA RA VÀO PHÒNG: Hãy XÓA hàm này đi để lớp cha nối Edge cho Bot đi qua.
    protected override void SetDoorEdge(bool locked) { }

    public override IEnumerator Open(Transform user, float angle, float time)
    {
        // Tính toán vị trí cần đến. Cánh phụ luôn trượt ngược chiều cánh chính.
        Vector3 primaryTarget = primaryClosedPos + slideOffset;
        Vector3 secondaryTarget = secondaryClosedPos - slideOffset;

        yield return StartCoroutine(SlideDoorsCoroutine(primaryTarget, secondaryTarget, time));

        SetCarve(true);
        isOpen = true; // Nhớ đảm bảo biến isOpen trong DoorInteractable là 'protected' nhé

    }

    public override IEnumerator Close(float time)
    {
        SetCarve(false);
        // Trượt về vị trí ban đầu
        yield return StartCoroutine(SlideDoorsCoroutine(primaryClosedPos, secondaryClosedPos, time));
        isOpen = false;
    }

    /// <summary>
    /// Coroutine chịu trách nhiệm di chuyển (trượt) mượt mà các cánh cửa
    /// </summary>
    private IEnumerator SlideDoorsCoroutine(Vector3 pTarget, Vector3 sTarget, float speed)
    {
        isOpenning = true; // Báo hiệu cửa đang chạy, không cho Interact chồng chéo

        bool isMoving = true;
        while (isMoving)
        {
            isMoving = false;

            // Di chuyển cánh chính (nếu có)
            if (primaryDoor != null && Vector3.Distance(primaryDoor.localPosition, pTarget) > 0.001f)
            {
                primaryDoor.localPosition = Vector3.MoveTowards(primaryDoor.localPosition, pTarget, speed * Time.deltaTime);
                isMoving = true;
            }

            // Di chuyển cánh phụ (nếu có)
            if (secondaryDoor != null && Vector3.Distance(secondaryDoor.localPosition, sTarget) > 0.001f)
            {
                secondaryDoor.localPosition = Vector3.MoveTowards(secondaryDoor.localPosition, sTarget, speed * Time.deltaTime);
                isMoving = true;
            }

            yield return null; // Chờ frame tiếp theo
        }

        // Khóa chặt vị trí khi đến đích (chống sai số)
        if (primaryDoor != null) primaryDoor.localPosition = pTarget;
        if (secondaryDoor != null) secondaryDoor.localPosition = sTarget;

        isOpenning = false;
    }
}
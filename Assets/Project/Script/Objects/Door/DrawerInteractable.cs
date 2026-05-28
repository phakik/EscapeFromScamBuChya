using System.Collections;
using UnityEngine;

public class DrawerInteractable : DoorInteractable
{
    [Header("Drawer Settings")]
    public Vector3 openOffset = new Vector3(0, 0, 0.5f); // Kéo ra theo trục nào? (VD: trục Z)

    private Vector3 closedPosition;

    protected override void Start()
    {
        // Gọi Start của lớp cha để setup obstacle các kiểu
        base.Start();
        closedPosition = doorTransform.localPosition;
    }

    // Tắt vụ nối node
    protected override void SetDoorEdge(bool locked) { }

    public override IEnumerator Open(Transform user, float angle, float time)
    {
        Vector3 targetPos = closedPosition + openOffset;
        SoundManager.Instance.PlaySound3D(closeSoundName, doorTransform.position, soundVolume, 0f);
        yield return StartCoroutine(SlideCoroutine(targetPos, time));

        SetCarve(true);
        isOpen = true;
    }

    public override IEnumerator Close(float time)
    {
        SetCarve(false);
        SoundManager.Instance.PlaySound3D(closeSoundName, doorTransform.position, soundVolume, 0f);
        yield return StartCoroutine(SlideCoroutine(closedPosition, time));
        isOpen = false;
    }

    // Coroutine mới: Trượt thay vì Xoay
    private IEnumerator SlideCoroutine(Vector3 targetPos, float speed)
    {
        isOpenning = true;
        // speed ở đây đang lấy từ openTime của bro (có thể chế lại thành unit/sec cho mượt)
        while (Vector3.Distance(doorTransform.localPosition, targetPos) > 0.01f)
        {
            doorTransform.localPosition = Vector3.MoveTowards(
                doorTransform.localPosition,
                targetPos,
                speed * Time.deltaTime
            );
            yield return null;
        }
        doorTransform.localPosition = targetPos;
        isOpenning = false;
    }

}
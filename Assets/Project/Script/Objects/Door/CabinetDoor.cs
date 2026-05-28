using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class CabinetDoor : DoorInteractable
{

    public bool xRotation;
    // Ghi đè SetDoorEdge và để trống -> Tủ không cần nối Node cho Bot đi qua
    protected override void SetDoorEdge(bool locked)
    {
        // Do nothing
    }

    // Ghi đè Open để mở fix cứng 1 hướng
    public override IEnumerator Open(Transform user, float angle, float time)
    {
        Quaternion targetRot;
        // Ép xoay đúng theo openAngle đã set trong Inspector (không check dot product nữa)
        if (xRotation)
        {
            targetRot = closedRotation * Quaternion.Euler(angle, 0f, 0f);
        }
        else
        {
            targetRot = closedRotation * Quaternion.Euler(0f, 0f, angle);
        }
        doorColli.isTrigger = true;
        SoundManager.Instance.PlaySound3D(openSoundName, doorTransform.position, 0.3f, 10f, user);
        yield return StartCoroutine(RotateDoorCoroutine(targetRot, time));

        //SetCarve(true);
        isOpen = true; // Lưu ý: Để lớp con truy cập được isOpen, trong lớp cha bro phải đổi 'private bool isOpen' thành 'protected bool isOpen'
        doorColli.isTrigger = false;

    }

}
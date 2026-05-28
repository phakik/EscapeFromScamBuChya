using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class DoorInteractable : MonoBehaviour, IInteractable
{
    [Header("References")]
    public Transform doorTransform;

    [Header("Door Settings")]
    public float openAngle = 90f;
    public float openTime = 200f;
    public bool startOpened = false;
    public bool isOpenning;
    public bool IsItemDoor;
    public string doorType;
    protected Collider doorColli;
    public bool isFinalDoor;

    [Header("Lock Settings")]
    public bool isLocked;

    [Tooltip("KÉO FILE ITEM DATA CỦA CHÌA KHÓA TỪ PROJECT VÀO ĐÂY!")]
    public ItemData requiredKeyData;

    [Header("Audio Settings")]
    [Tooltip("Tên file âm thanh khi MỞ cửa (VD: wood_door_open, metal_door_open)")]
    public string openSoundName = "Open Door"; // Tên mặc định

    [Tooltip("Tên file âm thanh khi ĐÓNG cửa (VD: wood_door_close, metal_door_close)")]
    public string closeSoundName = "Close Door"; // Tên mặc định
    public float soundVolume = 1;

    public bool consumeKeyOnUnlock = true;


    [Header("NavMesh")]
    public NavMeshObstacle doorObstacle;
    public bool useCarveWhenOpen = true;

    [Header("GraphSetting")]
    public PatrolNode nodeA;
    public PatrolNode nodeB;

    [Header("Global Auto Close")]
    public bool autoClose = false;
    public float autoCloseTime = 5f;
    private Coroutine autoCloseCoroutine;

    public float navmeshValidateTimeout = 1.0f;
    protected bool isOpen;
    protected Quaternion closedRotation;
    private Quaternion targetRotation;
    public bool IsOpen => isOpen;

    public bool CanBeOpenedByNPC => !isLocked;

    protected virtual void Start()
    {

        doorObstacle = GetComponentInChildren<NavMeshObstacle>();
        if (doorTransform == null) doorTransform = transform;
        closedRotation = doorTransform.localRotation;
        targetRotation = closedRotation;
        CheckOpen();
        doorType = "Door";
        if (!isLocked) StartCoroutine(DelaySetDoorEdge(false));
        else StartCoroutine(DelaySetDoorEdge(true));
        doorColli = this.gameObject.GetComponentInChildren<Collider>();
    }

    public IEnumerator DelaySetDoorEdge(bool locked)
    {
        yield return null;
        SetDoorEdge(locked);
    }

    public void CheckOpen()
    {
        if (startOpened)
        {
            targetRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
            doorTransform.localRotation = targetRotation;
            isOpen = true;
            isLocked = false;
            SetCarve(true);
        }
        else
        {
            targetRotation = closedRotation;
            isOpen = false;
            SetCarve(false);
        }
    }

    public void Interact(Transform user)
    {
        if (!isOpen)
        {
            if (user.gameObject.CompareTag(CONSTANT.PLAYER_TAG))
            {
                if (isOpenning) return;
            }
            if (!TryToUnlock()) return;
            StartCoroutine(OpenSequence(user));
        }
        else
        {
            if (autoCloseCoroutine != null)
            {
                StopCoroutine(autoCloseCoroutine);
                autoCloseCoroutine = null;
            }

            StopAllCoroutines();
            StartCoroutine(Close(openTime));
            return;
        }
    }

    private IEnumerator OpenSequence(Transform user)
    {
        yield return StartCoroutine(Open(user, openAngle, openTime));

        if (autoClose)
        {
            if (autoCloseCoroutine != null) StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = StartCoroutine(AutoCloseCountdown());
        }
    }

    private IEnumerator AutoCloseCountdown()
    {
        yield return new WaitForSeconds(autoCloseTime);
        if (isOpen) StartCoroutine(Close(openTime));
    }
    public virtual IEnumerator Open(Transform user, float openAngle, float openTime)
    {
        Vector3 toUser = (user.position - doorTransform.position).normalized;
        float dot = Vector3.Dot(toUser, doorTransform.forward);
        float finalAngle = (dot > 0f) ? openAngle : -openAngle;
        doorColli.isTrigger = true;

        targetRotation = closedRotation * Quaternion.Euler(0f, finalAngle, 0f);
        SoundManager.Instance.PlaySound3D(openSoundName, doorTransform.position, soundVolume, 10f, user);
        yield return StartCoroutine(RotateDoorCoroutine(targetRotation, openTime));

        if (isFinalDoor)
        {
            GameManager.Instance.LoadGameOver();
        }
        doorColli.isTrigger = false;
        SetCarve(true);
        isOpen = true;
    }

    protected virtual void SetDoorEdge(bool locked)
    {
        if (nodeA == null || nodeB == null) return;
        PatrolGraph.Instance.SetEdgeLocked(nodeA, nodeB, locked);
    }

    public virtual IEnumerator Close(float openTime)
    {
        SetCarve(false);
        doorColli.isTrigger = true;
        SoundManager.Instance.PlaySound3D(closeSoundName, doorTransform.position, soundVolume, 0f);
        yield return StartCoroutine(RotateDoorCoroutine(closedRotation, openTime));
        doorColli.isTrigger = false;
        isOpen = false;
    }

    public bool TryToUnlock()
    {
        if (!isLocked) return true;

        if (requiredKeyData == null)
        {
            Debug.Log("Door is locked but NO KEY DATA was assigned in the Inspector!");
            return false;
        }

        if (Inventory.Instance == null) return false;

        // Kiểm tra dựa trên id của ItemData
        if (!Inventory.Instance.HasItem(requiredKeyData.id))
        {
            Debug.Log($"Door locked. You need the key: {requiredKeyData.displayName}");
            ObserverEventBus.Publish(new PromptOverrideEvent($"You need: {requiredKeyData.displayName}", 2f));
            return false;
        }

        // Đã có chìa -> Mở khóa
        if (consumeKeyOnUnlock)
        {
            Inventory.Instance.RemoveItem(requiredKeyData.id);
        }

        isLocked = false;
        SetDoorEdge(false);

        return true;
    }

    public void ForceRebuildCarveByNudge()
    {
        if (doorObstacle == null) return;
        Vector3 p = doorObstacle.transform.position;
        doorObstacle.transform.position = p + Vector3.up * 0.001f;
        doorObstacle.transform.position = p;
    }

    public void SetCarve(bool on)
    {
        if (doorObstacle == null) return;
        doorObstacle.carving = on;
        ForceRebuildCarveByNudge();
    }

    public virtual IEnumerator RotateDoorCoroutine(Quaternion targetRot, float speedDegreesPerSec)
    {
        while (Quaternion.Angle(doorTransform.localRotation, targetRot) > 0.1f)
        {
            isOpenning = true;
            doorTransform.localRotation = Quaternion.RotateTowards(
                doorTransform.localRotation,
                targetRot,
                speedDegreesPerSec * Time.deltaTime
            );
            yield return null;
        }
        isOpenning = false;
        doorTransform.localRotation = targetRot;
    }

    public bool IsFullyOpen
    {
        get
        {
            if (!isOpen) return false;
            float angle = Quaternion.Angle(doorTransform.localRotation, targetRotation);
            return angle < 1f;
        }
    }

    public virtual string GetPromptText()
    {
        if (!isOpen)
        {
            if (isLocked)
            {
                if (requiredKeyData == null || Inventory.Instance == null)
                    return "Locked";

                if (!Inventory.Instance.HasItem(requiredKeyData.id))
                    return "Locked";

                return $"Use {requiredKeyData.displayName}";
            }
            return "Open " + doorType;
        }
        else
        {
            return "Close " + doorType;
        }
    }
}
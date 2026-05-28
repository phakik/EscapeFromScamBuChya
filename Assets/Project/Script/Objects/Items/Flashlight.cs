using UnityEngine;
using UnityEngine.Animations.Rigging; // Bắt buộc có dòng này để điều khiển IK

public class Flashlight : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light spotLight;
    [SerializeField] private Light pointLight;
    [SerializeField] private GameObject flashlightMesh;

    [Header("Animation & IK Config")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private string flashlightLayerName = "Hold Light";
    [SerializeField] private TwoBoneIKConstraint leftArmIK; // Kéo object LeftArm_IK vào đây
    [SerializeField] private float raiseSpeed = 5f;

    [Header("Item Config")]
    [SerializeField] private ItemData flashlightData;
    [SerializeField] private ItemData batteryData;

    [Header("Audio")]
    [SerializeField] private string clickSound;

    private bool hasFlashlight = false;
    private bool hasBattery = false;
    private bool isLightOn = false;

    private int layerIndex = -1;
    private float targetWeight = 0f;

    void Start()
    {
        if (spotLight != null) spotLight.enabled = false;
        if (pointLight != null) pointLight.enabled = false;
        if (flashlightMesh != null) flashlightMesh.SetActive(false);

        // Khởi tạo Animator Layer
        if (playerAnimator != null)
        {
            layerIndex = playerAnimator.GetLayerIndex(flashlightLayerName);
            if (layerIndex != -1) playerAnimator.SetLayerWeight(layerIndex, 0f);
        }

        // Khởi tạo IK Weight về 0 để tay thõng xuống lúc đầu
        if (leftArmIK != null) leftArmIK.weight = 0f;

        ObserverEventBus.Subscribe<ItemAddedEvent>(OnItemAdded);
        CheckInitialInventory();
    }

    void OnDestroy()
    {
        ObserverEventBus.Unsubscribe<ItemAddedEvent>(OnItemAdded);
    }

    private void OnItemAdded(ItemAddedEvent evt)
    {
        if (flashlightData != null && evt.item.id == flashlightData.id)
        {
            hasFlashlight = true;
            if (flashlightMesh != null) flashlightMesh.SetActive(true);

            // Kích hoạt giơ tay lên
            targetWeight = 1f;
        }
        else if (batteryData != null && evt.item.id == batteryData.id)
        {
            hasBattery = true;
        }
    }

    void Update()
    {
        // 1. Cập nhật Weight mượt mà cho cả Animator (ngón tay) và IK (cánh tay)
        HandleWeightTransitions();

        if (!hasFlashlight) return;

        // 2. Xử lý logic bật/tắt đèn
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (hasBattery)
            {
                isLightOn = !isLightOn;
                if (spotLight != null) spotLight.enabled = isLightOn;
                if (pointLight != null) pointLight.enabled = isLightOn;


                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlaySound2D(clickSound);
            }
            else
            {
                ObserverEventBus.Publish(new PromptOverrideEvent("REQUIRES BATTERY TO OPERATE", 2f));
            }
        }
    }

    private void HandleWeightTransitions()
    {
        // Lerp cho Animator Layer
        if (playerAnimator != null && layerIndex != -1)
        {
            float currentLayerWeight = playerAnimator.GetLayerWeight(layerIndex);
            playerAnimator.SetLayerWeight(layerIndex, Mathf.Lerp(currentLayerWeight, targetWeight, Time.deltaTime * raiseSpeed));
        }

        // Lerp cho Two Bone IK
        if (leftArmIK != null)
        {
            leftArmIK.weight = Mathf.Lerp(leftArmIK.weight, targetWeight, Time.deltaTime * raiseSpeed);
        }
    }

    private void CheckInitialInventory()
    {
        if (Inventory.Instance != null)
        {
            if (flashlightData != null && Inventory.Instance.HasItem(flashlightData.id))
            {
                hasFlashlight = true;
                if (flashlightMesh != null) flashlightMesh.SetActive(true);
                targetWeight = 1f;
            }
            if (batteryData != null && Inventory.Instance.HasItem(batteryData.id))
            {
                hasBattery = true;
            }
        }
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class PlayerDownScene : MonoBehaviour
{
    private Player player;

    [Header("Cutscene Config")]
    [SerializeField] private float lookAtEnemySpeed = 10f;
    [SerializeField] private float waitBeforeFall = 1.2f;
    [SerializeField] private float fallDuration = 1.0f;
    [SerializeField] private float groundHeightY = 0.2f;
    [SerializeField] private float rollAngle = 30f;
    public GameObject playerAvatar;

    // === 2 BIẾN MỚI CHO RUNG LẮC ===
    [Header("Camera Shake (Phase 1)")]
    [SerializeField] private float shakeIntensity = 0.5f; // Độ giật của camera (nhỏ thôi, 0.05 - 0.1 là vừa)
    [SerializeField] private float shakeSpeed = 5f; // Tốc độ rung (20-30 là đang hoảng loạn)

    [Header("VFX References")]
    [SerializeField] private Image flashImage;
    [SerializeField] private Image blackOutImage;

    [Header("Audio")]
    [SerializeField] private string electrocutedSound;
    [SerializeField] private string bodyFallSound;

    private Transform currentAttacker;
    private bool isCutsceneRunning;

    void Start()
    {
        player = GetComponent<Player>();
        ObserverEventBus.Subscribe<PlayerCaughtEvent>(OnPlayerCaught);
    }

    void OnDestroy()
    {
        ObserverEventBus.Unsubscribe<PlayerCaughtEvent>(OnPlayerCaught);
    }

    private void OnPlayerCaught(PlayerCaughtEvent evt)
    {
        if (isCutsceneRunning || player.isDead) return;

        currentAttacker = evt.EnemyTransform;
        StartCoroutine(ExecuteDownCutscene());
    }

    private IEnumerator ExecuteDownCutscene()
    {
        isCutsceneRunning = true;
        player.isDead = true;

        player.playerRigi.linearVelocity = Vector3.zero;
        player.playerRigi.isKinematic = true;
        playerAvatar.SetActive(false);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound2D(electrocutedSound,1f);

        flashImage.color = new Color(1, 1, 1, 0.8f);
        yield return new WaitForSeconds(0.5f);
        flashImage.color = new Color(1, 1, 1, 0f);
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound2D("Tom Scream", 1f);

        Vector3 startCameraPos = player.cameraPivot.localPosition;
        float startPitch = player.cameraPivot.localRotation.eulerAngles.x;
        startPitch = (startPitch > 180) ? startPitch - 360 : startPitch;


        // ==========================================
        // GIAI ĐOẠN 1: ĐỨNG CHỊU TRẬN + RUNG LẮC CAMERA
        // ==========================================
        float waitElapsed = 0f;
        // Lưu lại vị trí local gốc của cái Camera bên trong Pivot
        Vector3 originalCamLocalPos = player.playerCam.transform.localPosition;

        while (waitElapsed < waitBeforeFall)
        {
            waitElapsed += Time.deltaTime;
            ForceLookAtEnemy();

            // --- LOGIC RUNG LẮC BẰNG PERLIN NOISE ---
            // Trừ 0.5 rồi nhân 2 để giá trị trả về nằm trong khoảng [-1, 1] thay vì [0, 1]
            float offsetX = (Mathf.PerlinNoise(Time.time * shakeSpeed, 0f) - 0.5f) * 2f * shakeIntensity;
            float offsetY = (Mathf.PerlinNoise(0f, Time.time * shakeSpeed) - 0.5f) * 2f * shakeIntensity;

            // Add độ rung vào Camera (Không add vào pivot để không ảnh hưởng quỹ đạo ngã)
            player.playerCam.transform.localPosition = originalCamLocalPos + new Vector3(offsetX, offsetY, 0f);

            yield return null;
        }

        // Chốt chặn: Trả Camera về đúng vị trí giữa ngay trước khi ngã xuống
        player.playerCam.transform.localPosition = originalCamLocalPos;


        // ==========================================
        // GIAI ĐOẠN 2: GỤC NGÃ (Hạ cam xuống đất + Nghiêng)
        // ==========================================
        float elapsed = 0f;
        bool playedFallSound = false;

        while (elapsed < fallDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fallDuration;
            t = t * t * (3f - 2f * t);

            ForceLookAtEnemy();

            float currentHeight = Mathf.Lerp(startCameraPos.y, groundHeightY, t);
            player.cameraPivot.localPosition = new Vector3(startCameraPos.x, currentHeight, startCameraPos.z);

            float currentRoll = Mathf.Lerp(0f, rollAngle, t);
            player.cameraPivot.localRotation = Quaternion.Euler(startPitch, 0f, currentRoll);

            if (!playedFallSound && t > 0.7f)
            {
                playedFallSound = true;
                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlaySound3D(bodyFallSound, transform.position, 1f, 0f, transform);
            }

            yield return null;
        }

        // ==========================================
        // GIAI ĐOẠN 3: FADE ĐEN MÀN HÌNH
        // ==========================================
        float fadeElapsed = 0f;
        float fadeTime = 1.5f;
        while (fadeElapsed < fadeTime)
        {
            fadeElapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, fadeElapsed / fadeTime);
            blackOutImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

         GameManager.Instance.EnterGameOver();

    }

    private void ForceLookAtEnemy()
    {
        if (currentAttacker != null && player.playerCam != null)
        {
            Vector3 targetLookPoint = currentAttacker.position + Vector3.up * 2.5f;
            Vector3 dir = targetLookPoint - player.playerCam.transform.position;

            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                player.playerCam.transform.rotation = Quaternion.Slerp(
                    player.playerCam.transform.rotation,
                    targetRot,
                    Time.deltaTime * lookAtEnemySpeed);
            }
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Library")]
    [Tooltip("Kéo thả tất cả các AudioClip vào đây")]
    [SerializeField] private List<AudioClip> audioClips = new List<AudioClip>();

    // Dictionary giúp tìm âm thanh ngay lập tức (không cần vòng lặp foreach)
    private Dictionary<string, AudioClip> clipDict = new Dictionary<string, AudioClip>();

    [Header("Pool Settings")]
    [SerializeField] private AudioSource audioPrefab;
    [SerializeField] private int initialPoolSize = 10;

    // Queue (Hàng đợi) là cấu trúc hoàn hảo nhất cho Object Pooling
    private Queue<AudioSource> audioPool = new Queue<AudioSource>();

    [Header("Global Settings")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public bool isMuted = false;

    private void Awake()
    {
        // 1. Singleton Setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Giữ SoundManager qua mọi Scene

        // 2. Chuyển List sang Dictionary để tra cứu siêu nhanh
        foreach (var clip in audioClips)
        {
            if (clip != null && !clipDict.ContainsKey(clip.name.ToLower()))
            {
                clipDict.Add(clip.name.ToLower(), clip);
            }
        }

        // 3. Khởi tạo sẵn một lượng AudioSource (Pre-warm Pool)
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateNewAudioSource();
        }

        // 4. Load Setting cũ
        isMuted = PlayerPrefs.GetInt("SOUND_MUTE", 0) == 1;
        sfxVolume = PlayerPrefs.GetFloat("SOUND_VOL", 1f);
    }

    // ==========================================
    // CÁC HÀM PHÁT ÂM THANH
    // ==========================================

    /// <summary>
    /// Phát âm thanh 2D (Tiếng UI, Tiếng hệ thống, Tiếng trong đầu Player)
    /// </summary>
    public AudioSource PlaySound2D(string soundName, float volumeMultiplier = 1f)
    {
        if (isMuted) return null;

        AudioClip clip = GetClip(soundName);
        if (clip == null) return null;

        AudioSource source = GetSourceFromPool();
        // BỎ DÒNG CAMERA ĐI - Dùng luôn vị trí của SoundManager vì 2D không quan trọng vị trí
        source.transform.position = transform.position;
        source.spatialBlend = 0f; // 0 = 2D (Nghe đều 2 tai)

        PlayAndAutoDisable(source, clip, volumeMultiplier);
        return source;
    }

    /// <summary>
    /// Phát âm thanh 3D tại một vị trí (Tiếng bước chân, Tiếng súng, Tiếng vỡ đồ)
    /// Tích hợp báo động cho Bot AI (MakeNoise)
    /// </summary>
   // THÊM THAM SỐ 'Transform instigator = null' VÀO CUỐI HÀM
    // 1. Thêm Transform attachTo = null vào cuối
    public AudioSource PlaySound3D(string soundName, Vector3 position, float volumeMultiplier = 1f, float noiseRadius = 0f, Transform instigator = null, Transform attachTo = null)
    {
        if (isMuted) return null;

        AudioClip clip = GetClip(soundName);
        if (clip == null) return null;

        AudioSource source = GetSourceFromPool();

        // 2. LOGIC GẮN LOA LÊN NGƯỜI
        if (attachTo != null)
        {
            source.transform.SetParent(attachTo); // Bám theo Player
            source.transform.localPosition = Vector3.zero; // Nằm giữa người
        }
        else
        {
            source.transform.position = position; // Chế độ bình thường (cố định)
        }

        source.spatialBlend = 1f;
        source.maxDistance = noiseRadius > 0 ? noiseRadius : 20f;

        PlayAndAutoDisable(source, clip, volumeMultiplier);

        if (noiseRadius > 0f)
        {
            MakeNoiseForAI(position, noiseRadius, instigator);
        }

        return source;
    }

    private IEnumerator ReturnToPoolAfterDelay(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);

        source.Stop();
        source.clip = null;

        // 3. NHỚ ĐƯA NÓ VỀ LẠI SOUNDMANAGER ĐỂ KHÔNG BỊ RÁC PHÂN MẢNH
        source.transform.SetParent(transform);

        source.gameObject.SetActive(false);
        audioPool.Enqueue(source);
    }



    // ==========================================
    // LOGIC HỆ THỐNG (POOLING)
    // ==========================================

    private AudioClip GetClip(string soundName)
    {
        if (clipDict.TryGetValue(soundName.ToLower(), out AudioClip clip))
        {
            return clip;
        }
        Debug.LogWarning($"SoundManager: Không tìm thấy âm thanh tên [{soundName}]");
        return null;
    }

    private AudioSource GetSourceFromPool()
    {
        if (audioPool.Count > 0)
        {
            return audioPool.Dequeue(); // Lấy 1 cái ra khỏi hàng đợi
        }
        // Nếu hết hàng thì tạo thêm
        return CreateNewAudioSource();
    }

    private AudioSource CreateNewAudioSource()
    {
        AudioSource newSource = Instantiate(audioPrefab, transform);
        newSource.gameObject.SetActive(false);
        // Cài đặt 3D cơ bản
        newSource.rolloffMode = AudioRolloffMode.Linear;
        return newSource;
    }

    private void PlayAndAutoDisable(AudioSource source, AudioClip clip, float volMult)
    {
        source.gameObject.SetActive(true);
        source.clip = clip;
        source.volume = sfxVolume * volMult;
        source.Play();

        // Khởi động Coroutine tự động cất AudioSource đi khi phát xong
        StartCoroutine(ReturnToPoolAfterDelay(source, clip.length));
    }

    // ==========================================
    // TÍCH HỢP AI SENSOR
    // ==========================================

    // THÊM THAM SỐ INSTIGATOR VÀO ĐÂY VÀ LOGIC CHECK
    private void MakeNoiseForAI(Vector3 origin, float radius, Transform instigator)
    {
        Collider[] hits = Physics.OverlapSphere(origin, radius);
        foreach (Collider hit in hits)
        {
            // === LOGIC CỨU CÁNH Ở ĐÂY ===
            // Nếu có kẻ chủ mưu, và cái Collider này thuộc về kẻ chủ mưu (chính nó hoặc object con của nó) -> BỎ QUA!
            if (instigator != null && (hit.transform == instigator || hit.transform.IsChildOf(instigator)))
            {
                continue;
            }

            if (hit.TryGetComponent<EnemySensor>(out EnemySensor sensor))
            {
                sensor.HearNoise(origin, radius);
            }
        }
    }

    // ==========================================
    // CÀI ĐẶT
    // ==========================================

    public void ToggleMute(bool mute)
    {
        isMuted = mute;
        PlayerPrefs.SetInt("SOUND_MUTE", isMuted ? 1 : 0);

        // Cập nhật ngay lập tức các âm thanh đang phát
        foreach (Transform child in transform)
        {
            if (child.TryGetComponent<AudioSource>(out AudioSource src) && src.isPlaying)
            {
                src.mute = isMuted;
            }
        }
    }

    public void SetVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("SOUND_VOL", sfxVolume);

        foreach (Transform child in transform)
        {
            if (child.TryGetComponent<AudioSource>(out AudioSource src) && src.isPlaying)
            {
                src.volume = sfxVolume; // Cập nhật volume trực tiếp
            }
        }
    }
}
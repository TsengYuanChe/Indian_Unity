using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BGMManager : MonoBehaviour
{
    private static BGMManager instance;
    private AudioSource audioSource;
    private AudioClip[] bgmClips;

    void Awake()
    {
        // 確保全場景只會有一個 BGMManager
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;          // 持續播放
        audioSource.playOnAwake = false;  // 不要自動播，等我們手動開始
        audioSource.spatialBlend = 0f;    // 設成 2D 音效（整個場景都聽得到）

        // 從 Resources/Audio/BGM 載入所有 mp3
        bgmClips = Resources.LoadAll<AudioClip>("Audio/BGM");

        if (bgmClips.Length == 0)
        {
            Debug.LogWarning("[BGMManager] 沒有找到任何 BGM 音樂檔，請放到 Assets/Resources/Audio/BGM/");
        }
        else
        {
            PlayRandomBGM();
        }
    }

    public void PlayRandomBGM()
    {
        if (bgmClips == null || bgmClips.Length == 0) return;
        int idx = Random.Range(0, bgmClips.Length);
        audioSource.clip = bgmClips[idx];
        audioSource.Play();
        Debug.Log($"[BGMManager] 播放隨機 BGM: {bgmClips[idx].name}");
    }
}
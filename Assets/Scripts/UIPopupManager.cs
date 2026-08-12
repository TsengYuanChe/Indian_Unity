using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIPopupManager : MonoBehaviour
{
    public static UIPopupManager Instance { get; private set; }

    [Header("References")]
    public Canvas canvas;           // 指到場景中的 Canvas
    public GameObject popupPrefab;  // 指到 UI/PopupPanel.prefab

    [Header("Behavior")]
    public float defaultDuration = 3f; // 預設顯示秒數
    public bool fadeInOut = false;     // 要不要淡入淡出
    public float fadeTime = 0.25f;

    [Header("Random Image Settings")]
    [Tooltip("是否啟用隨機圖片")]
    public bool useRandomImage = true;
    [Tooltip("隨機圖片數量 (例如 Image)")]
    public int randomImageCount = 41;
    [Header("Audio Settings")]
    [Header("Audio Settings")]
    public AudioClip popupSfx;     // 一般彈出音效
    [Range(0f,1f)] public float popupSfxVolume = 1f;
    public AudioClip endSfx;       // 結束/通關音效
    [Range(0f,1f)] public float endSfxVolume = 1f;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (!canvas) canvas = GetComponent<Canvas>();

        audioSource = GetComponent<AudioSource>();
        if (!audioSource) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D 聲音
    }

    /// <summary>
    /// 顯示一個 Popup，icon 可為 null，duration 秒後自動消失
    /// </summary>
    public void Show(string message, Sprite icon = null, float? duration = null)
    {
        if (!ValidateBasics()) return;
        StartCoroutine(CoShow(message, icon, duration ?? defaultDuration, 0, isEnd:false));
    }
    
    /// <summary>
    /// 顯示一個 Popup，附帶次數（若 CountText 不存在或 count<=0 就不顯示次數）。
    /// </summary>
    public void ShowWithCount(string message, int count, Sprite icon = null, float? duration = null, bool isEnd = false)
    {
        if (!ValidateBasics()) return;
        StartCoroutine(CoShow(message, icon, duration ?? defaultDuration, count, isEnd));
    }

    private bool ValidateBasics()
    {
        if (!canvas)
        {
            Debug.LogWarning("[UIPopupManager] Canvas 未指定（請將腳本掛在 Canvas 或指派 canvas 欄位）。");
            return false;
        }
        if (!popupPrefab)
        {
            Debug.LogWarning("[UIPopupManager] popupPrefab 未指定（請指向 UI/PopupPanel.prefab）。");
            return false;
        }
        return true;
    }

    private IEnumerator CoShow(string message, Sprite icon, float duration, int count = 0, bool isEnd = false)
    {
        if (audioSource != null)
        {
            if (isEnd && endSfx != null) audioSource.PlayOneShot(endSfx, endSfxVolume);
            else if (!isEnd && popupSfx != null) audioSource.PlayOneShot(popupSfx, popupSfxVolume);
        }

        var go = Instantiate(popupPrefab, canvas.transform);
        go.SetActive(true);

        // 抓子物件
        var imageObj = go.transform.Find("Icon")?.GetComponent<Image>();
        var textObj = go.transform.Find("Text")?.GetComponent<TMP_Text>();
        var countObj = go.transform.Find("CountText")?.GetComponent<TMP_Text>();
        var cg = go.GetComponent<CanvasGroup>() ?? go.AddComponent<CanvasGroup>();

        if (icon == null && useRandomImage && randomImageCount > 0)
        {
            int rand = Random.Range(1, randomImageCount + 1);
            string path = $"Image/Indian/Image{rand}";
            var randSprite = Resources.Load<Sprite>(path);
            if (randSprite != null) icon = randSprite;
            else Debug.LogWarning($"[UIPopupManager] 找不到圖片 {path}，請確認放在 Resources/Images 下。");
        }

        if (imageObj)
        {
            imageObj.gameObject.SetActive(icon != null);
            if (icon)
            {
                imageObj.sprite = icon;
                imageObj.preserveAspect = true;
            }
        }

        if (textObj) textObj.text = message ?? "";

        if (countObj)
        {
            if (count > 0)
            {
                countObj.gameObject.SetActive(true);
                countObj.text = $"遇到{count}次印度人";
            }
            else
            {
                countObj.gameObject.SetActive(false);
            }
        }

        // 淡入
        if (fadeInOut)
        {
            cg.alpha = 0f;
            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
                yield return null;
            }
        }
        else cg.alpha = 1f;

        // 停留
        yield return new WaitForSeconds(duration);

        // 淡出
        if (fadeInOut)
        {
            float t = 0f;
            while (t < fadeTime)
            {
                t += Time.deltaTime;
                cg.alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
                yield return null;
            }
        }

        Destroy(go);
    }
}
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class ChestChanger : MonoBehaviour
{
    private SpriteRenderer sr;
    private BoxCollider2D col;
    private Sprite[] chestSkins;

    private Vector2 targetWorldSize;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();

        // 設定目標尺寸：直接用 BoxCollider2D.size
        targetWorldSize = col.size;  // 世界單位
        Debug.Log($"[ChestChanger] 使用 BoxCollider2D.size 作為目標尺寸：{targetWorldSize}");

        // 載入 Resources/Images/Player 下的所有圖片
        chestSkins = Resources.LoadAll<Sprite>("Image/Chest");
        if (chestSkins == null || chestSkins.Length == 0)
        {
            Debug.LogWarning("[ChestChanger] 沒有載到任何圖片，請確認放在 Resources/Image/Chest/ 下。");
        }
        else
        {
            Debug.Log($"[ChestChanger] 成功載入 {chestSkins.Length} 張 Chest 圖片。");
        }
    }

    /// <summary>隨機換皮膚，並等比例縮放到 BoxCollider2D 大小</summary>
    public void SetRandomSkin()
    {
        if (chestSkins == null || chestSkins.Length == 0) return;

        int idx = Random.Range(0, chestSkins.Length);
        SetSkin(chestSkins[idx]);

        Debug.Log($"[ChestChanger] 換成第 {idx} 張圖片 ({chestSkins[idx].name})");
    }

    private void SetSkin(Sprite sprite)
    {
        if (sprite == null) return;

        sr.sprite = sprite;

        // 取得圖片原始大小（單位：世界座標）
        Vector2 spriteSize = sprite.bounds.size;

        if (spriteSize.x <= 0f || spriteSize.y <= 0f) return;

        // 算出等比縮放因子 → fit inside collider
        float scaleX = targetWorldSize.x / spriteSize.x;
        float scaleY = targetWorldSize.y / spriteSize.y;
        float uniform = Mathf.Min(scaleX, scaleY);

        transform.localScale = new Vector3(uniform, uniform, 1f);

        Debug.Log($"[ChestChanger] 目標尺寸: {targetWorldSize}, 原圖尺寸: {spriteSize}, 縮放因子: {uniform:0.###}");
    }
}
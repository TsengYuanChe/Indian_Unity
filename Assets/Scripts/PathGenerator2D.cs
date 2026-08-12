using System.Collections.Generic;
using UnityEngine;

public class PathGenerator2D : MonoBehaviour
{
    [Header("Local Area (Path bounds in local space)")]
    public Rect area = new Rect(-6f, -3f, 12f, 6f); // x,y,width,height (本地)

    [Header("Shape")]
    [Range(3, 300)] public int pointCount = 12;   // 節點數
    [Range(0f, 50f)] public float amplitude = 1.2f; // 垂直擺動幅度
    [Range(0.1f, 10f)] public float noiseScale = 1.0f; // Perlin 縮放（越大起伏越快）
    [Range(0f, 1f)] public float smooth = 0.35f;  // 0=不平滑, 1=很平滑

    [Header("Random Seed")]
    public bool useFixedSeed = false;
    public int fixedSeed = 12345;

    public List<Vector2> Generate(int? overrideSeed = null)
    {
        int seed = useFixedSeed ? fixedSeed : (overrideSeed ?? Random.Range(int.MinValue, int.MaxValue));
        var rng = new System.Random(seed);

        var pts = new List<Vector2>(pointCount);
        float x0 = area.xMin, x1 = area.xMax;
        float step = (x1 - x0) / (pointCount - 1);

        float baseY = Mathf.Lerp(area.yMin + area.height * 0.3f, area.yMax - area.height * 0.3f, 0.5f);

        float perlinOffset = (float)rng.NextDouble() * 1000f;

        for (int i = 0; i < pointCount; i++)
        {
            float x = x0 + step * i;
            float t = i / (float)(pointCount - 1);
            // Perlin + 少量隨機抖動
            float y = baseY + (Mathf.PerlinNoise(perlinOffset + t * noiseScale, 0f) - 0.5f) * 2f * amplitude;
            y += ((float)rng.NextDouble() - 0.5f) * 0.15f * amplitude;
            // 夾在邊界內（留一點margin）
            float margin = Mathf.Max(0.2f, amplitude * 0.2f);
            y = Mathf.Clamp(y, area.yMin + margin, area.yMax - margin);

            pts.Add(new Vector2(x, y));
        }

        if (smooth > 0f) pts = Smooth(pts, Mathf.Clamp01(smooth));
        return pts;
    }

    // 簡單平滑：移動平均 + 端點固定
    private List<Vector2> Smooth(List<Vector2> src, float amount)
    {
        if (src.Count < 3) return src;
        var dst = new List<Vector2>(src);
        int iter = Mathf.RoundToInt(Mathf.Lerp(0f, 6f, amount)); // 最多做 6 輪
        for (int k = 0; k < iter; k++)
        {
            for (int i = 1; i < src.Count - 1; i++)
            {
                dst[i] = Vector2.Lerp(src[i], (src[i - 1] + src[i] + src[i + 1]) / 3f, 0.6f);
            }
            // 下一輪基於上一輪
            for (int i = 1; i < src.Count - 1; i++) src[i] = dst[i];
        }
        return src;
    }

    private void OnDrawGizmosSelected()
    {
        // 畫出本地區域（編輯輔助）
        Gizmos.color = new Color(0.2f, 1f, 0.2f, 0.15f);
        var a = transform.TransformPoint(new Vector2(area.xMin, area.yMin));
        var b = transform.TransformPoint(new Vector2(area.xMax, area.yMin));
        var c = transform.TransformPoint(new Vector2(area.xMax, area.yMax));
        var d = transform.TransformPoint(new Vector2(area.xMin, area.yMax));
        Gizmos.DrawLine(a, b); Gizmos.DrawLine(b, c); Gizmos.DrawLine(c, d); Gizmos.DrawLine(d, a);
    }
}
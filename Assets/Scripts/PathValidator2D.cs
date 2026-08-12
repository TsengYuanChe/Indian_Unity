using System.Collections.Generic;
using UnityEngine;

public class PathValidator2D : MonoBehaviour
{
    [Header("Path (Local Points)")]
    [Tooltip("以本地座標定義的路徑節點；按順序連成折線")]
    public List<Vector2> points = new List<Vector2>();

    [Header("Refs & Settings")]
    public Transform player;                 // 需指到 Player
    [Tooltip("允許離路徑的距離（世界座標）")]
    public float tolerance = 0.8f;
    [Tooltip("離線寬限秒數，避免抖動誤判")]
    public float offPathGraceTime = 0.15f;
    [Tooltip("偏離時是否瞬間傳回最近合法點")]
    public bool snapBackToLastValid = true;
    [Tooltip("偏離後只提示一次（回到路線前不再重複）")]
    public bool popupOnlyOnceUntilReturn = true;

    [Header("Off-Path Popup")]
    public List<string> popupMessages = new List<string>();
    public Sprite offPathIcon;
    public float popupSeconds = 3f;

    // 內部狀態
    private float _offTimer;
    private bool _popupShown;
    private Vector2 _lastValidPos;
    private bool _isInitialized;
    public static int count { get; private set; } = 0;

    // ─────────────────────────────────────────────────────────────────────────────

    /// <summary>由外部在產生完路徑後呼叫，動態設定折線（本地座標）。</summary>
    public void SetPath(List<Vector2> localPoints)
    {
        points = localPoints ?? new List<Vector2>();
#if UNITY_EDITOR
        UnityEditor.SceneView.RepaintAll();
#endif
    }

    /// <summary>把最近合法點初始化為起點（建議在放好 Player 之後呼叫一次）。</summary>
    public void InitializeLastValidToStart()
    {
        if (points != null && points.Count > 0)
        {
            _lastValidPos = transform.TransformPoint(points[0]);
            _isInitialized = true;
        }
    }

    private void Reset()
    {
        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    private void Start()
    {
        // 若外部忘了呼叫 InitializeLastValidToStart，這裡幫忙做一次
        if (!_isInitialized && points != null && points.Count > 0)
        {
            InitializeLastValidToStart();
        }
    }

    private void Update()
    {
        if (player == null || points == null || points.Count < 2) return;

        bool onPath = IsOnPath(player.position, out var nearestWorld);

        if (onPath)
        {
            _offTimer = 0f;
            _lastValidPos = nearestWorld;
            // 回到路徑後允許再次提示
            if (!popupOnlyOnceUntilReturn) _popupShown = false;
            else _popupShown = false; // 回到路徑就重置，直到下次再偏離時可再提示
        }
        else
        {
            _offTimer += Time.deltaTime;
            if (_offTimer >= offPathGraceTime && !_popupShown)
            {
                _popupShown = true;
                count++;

                string msg;
                if (popupMessages != null && popupMessages.Count > 0)
                {
                    int idx = Random.Range(0, popupMessages.Count);
                    msg = popupMessages[idx];
                }
                else
                {
                    msg = "你遇到印度人囉：）";
                }

                // 顯示圖片＋文字的 Popup（3 秒後自動關閉）
                UIPopupManager.Instance?.ShowWithCount(
                    msg,
                    count,
                    offPathIcon,
                    popupSeconds > 0 ? popupSeconds : 3f,
                    isEnd:false
                );

                if (snapBackToLastValid && player != null)
                {
                    player.position = _lastValidPos;
                    // 立刻清空 Timer，避免連續判定
                    _offTimer = 0f;
                }
            }
        }
    }

    /// <summary>回傳玩家是否在路徑走廊內，並輸出最近點（世界座標）。</summary>
    public bool IsOnPath(Vector2 worldPos, out Vector2 nearestPointWorld)
    {
        Vector2 bestPt = Vector2.zero;
        float bestSqr = float.PositiveInfinity;

        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector2 a = transform.TransformPoint(points[i]);
            Vector2 b = transform.TransformPoint(points[i + 1]);

            Vector2 proj = ProjectPointOnSegment(worldPos, a, b);
            float sqr = (worldPos - proj).sqrMagnitude;
            if (sqr < bestSqr) { bestSqr = sqr; bestPt = proj; }
        }

        nearestPointWorld = bestPt;
        return bestSqr <= tolerance * tolerance;
    }

    private static Vector2 ProjectPointOnSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float len2 = ab.sqrMagnitude;
        if (len2 <= Mathf.Epsilon) return a;
        float t = Vector2.Dot(p - a, ab) / len2;
        t = Mathf.Clamp01(t);
        return a + t * ab;
    }

    // ───────────────────────────────────────── Gizmos（編輯器可視化） ─────────────

    private void OnDrawGizmos()
    {
        if (points == null || points.Count < 2) return;

        // 畫路徑線
        Gizmos.color = new Color(0f, 0.7f, 1f, 1f);
        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 a = transform.TransformPoint(points[i]);
            Vector3 b = transform.TransformPoint(points[i + 1]);
            Gizmos.DrawLine(a, b);
        }

        // 畫節點
        Gizmos.color = new Color(0f, 0.6f, 1f, 1f);
        foreach (var lp in points)
            Gizmos.DrawSphere(transform.TransformPoint(lp), 0.06f);

        // 起終點
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.TransformPoint(points[0]), 0.1f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.TransformPoint(points[points.Count - 1]), 0.1f);

        // 大略畫出「容差走廊」
        Gizmos.color = new Color(0f, 0.7f, 1f, 0.12f);
        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 a = transform.TransformPoint(points[i]);
            Vector3 b = transform.TransformPoint(points[i + 1]);
            DrawThickSegmentGizmo(a, b, tolerance);
        }
    }

    private void DrawThickSegmentGizmo(Vector3 a, Vector3 b, float radius)
    {
        Vector3 dir = (b - a).normalized;
        Vector3 n = new Vector3(-dir.y, dir.x, 0f) * radius;
        Vector3 a1 = a + n, a2 = a - n, b1 = b + n, b2 = b - n;
        Gizmos.DrawLine(a1, b1);
        Gizmos.DrawLine(a2, b2);
        Gizmos.DrawLine(a1, a2);
        Gizmos.DrawLine(b1, b2);
    }
    public static void ResetCount()
    {
        count = 0;
    }
}
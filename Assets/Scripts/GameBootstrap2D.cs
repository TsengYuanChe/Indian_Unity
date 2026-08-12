using System.Collections.Generic;
using UnityEngine;

public class GameBootstrap2D : MonoBehaviour
{
    [Header("Refs")]
    public PathGenerator2D generator;   // Path 上的 PathGenerator2D
    public PathValidator2D validator;   // Path 上的 PathValidator2D
    public Transform player;            // Player 物件
    public Transform chest;             // 終點/寶箱

    [Header("Path Settings")]
    [Tooltip("玩家可偏離路徑的距離（世界單位）")]
    public float tolerance = 0.8f;
    [Tooltip("偏離就自動拉回最近合法點")]
    public bool snapBackToLastValid = true;
    [Tooltip("偏離後多久才判定（秒）")]
    public float offPathGraceTime = 0.15f;

    [Header("Random Seed")]
    [Tooltip("每次啟動都隨機（取消勾選則使用 fixedSeed）")]
    public bool randomSeedEveryRun = true;
    public int fixedSeed = 20250913;

    private void Awake()
    {
        // 自動補參考（防手動遺漏）
        if (!generator) generator = GetComponent<PathGenerator2D>();
        if (!validator) validator = GetComponent<PathValidator2D>();
        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    private void Start()
    {
        if (!generator || !validator)
        {
            Debug.LogError("[GameBootstrap2D] 缺少 PathGenerator2D 或 PathValidator2D。");
            return;
        }

        // 1) 產生路徑（本地座標）
        int? seed = randomSeedEveryRun ? (int?)null : fixedSeed;
        List<Vector2> localPath = generator.Generate(seed);
        if (localPath == null || localPath.Count < 2)
        {
            Debug.LogError("[GameBootstrap2D] 生成路徑失敗或節點不足。");
            return;
        }

        // 2) 指派給 Validator + 參數
        validator.SetPath(localPath);
        validator.tolerance = tolerance;
        validator.snapBackToLastValid = snapBackToLastValid;
        validator.offPathGraceTime = offPathGraceTime;

        // 3) 放置 Player / Chest 到起終點
        Vector3 startWorld = validator.transform.TransformPoint(localPath[0]);
        Vector3 endWorld = validator.transform.TransformPoint(localPath[^1]);

        if (player)
        {
            var skin = player.GetComponent<PlayerSkinChanger>();
            if (skin) skin.SetRandomSkin();
            var rb = player.GetComponent<Rigidbody2D>();
            if (rb)
            {
                rb.velocity = Vector2.zero;
                rb.angularVelocity = 0f;
                rb.gravityScale = 0f;     // 上視角/平面移動建議 0
                rb.freezeRotation = true;
            }
            player.position = startWorld;
            validator.player = player;    // 別忘了把 player 指給 validator
        }
        else
        {
            Debug.LogWarning("[GameBootstrap2D] 尚未指定 Player 參考。");
        }

        if (chest)
        {
            chest.position = endWorld;

            var chestChanger = chest.GetComponent<ChestChanger>();
            if (chestChanger) chestChanger.SetRandomSkin();
        }

        // 4) 初始化「最後合法點」為起點（關鍵！）
        validator.InitializeLastValidToStart();

        Debug.Log("[GameBootstrap2D] 路徑生成完成，起點/終點已配置。");
    }

    public void Restart()
    {
        PathValidator2D.ResetCount();
        Start();
    }
}
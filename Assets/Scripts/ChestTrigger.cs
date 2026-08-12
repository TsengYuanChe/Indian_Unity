using UnityEngine;

public class ChestTrigger : MonoBehaviour
{
    public Sprite chestIcon;
    public GameBootstrap2D bootstrap;
    [TextArea] public string chestText = "你成功抵達寶箱！";
    public float seconds = 5f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        Debug.Log("[ChestTrigger] Player entered chest trigger"); // 觀察 Console
        UIPopupManager.Instance?.ShowWithCount("生日快樂", PathValidator2D.count, chestIcon, seconds, isEnd:true);
        Invoke(nameof(RestartGame), seconds);
    }
    private void RestartGame()
    {
        bootstrap.Restart();
    }
}
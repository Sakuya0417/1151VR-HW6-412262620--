using UnityEngine;

/// <summary>
/// 產生器（Factory）：每隔 interval 秒，在九宮格上方的隨機位置產生 Apple 或 Bomb。
/// 參數皆可在 Inspector 調整（Interval / Speed / BombRate）。
/// </summary>
public class ItemFactory : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("可調參數")]
    [Tooltip("產生間隔（秒）")]
    public float interval = 1.0f;
    [Tooltip("掉落速度（單位/秒）")]
    public float speed = 4f;
    [Range(0f, 1f), Tooltip("產生炸彈的機率")]
    public float bombRate = 0.2f;

    [Header("生成位置")]
    public float spawnHeight = 6.5f;
    public float cellSize = 2f;
    public int gridSize = 3;
    [Tooltip("在格子內的隨機偏移量，讓位置不要太死板")]
    public float jitter = 0.4f;

    [HideInInspector] public bool running;

    float timer;

    void Update()
    {
        if (!running) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer -= interval;
            Spawn();
        }
    }

    void Spawn()
    {
        bool isBomb = Random.value < bombRate;
        GameObject prefab = isBomb ? bombPrefab : applePrefab;
        if (prefab == null) return;

        // 隨機挑九宮格其中一格，再加一點偏移
        int half = gridSize / 2;
        int ix = Random.Range(-half, half + 1);
        int iz = Random.Range(-half, half + 1);
        Vector3 pos = new Vector3(
            ix * cellSize + Random.Range(-jitter, jitter),
            spawnHeight,
            iz * cellSize + Random.Range(-jitter, jitter));

        GameObject go = Instantiate(prefab, pos, Quaternion.identity);
        FallingItem item = go.GetComponent<FallingItem>();
        if (item != null)
            item.speed = speed * Random.Range(0.9f, 1.15f); // 每顆速度略有差異
    }
}

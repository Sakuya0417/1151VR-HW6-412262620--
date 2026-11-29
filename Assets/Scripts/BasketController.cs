using System;
using UnityEngine;

/// <summary>
/// 籐籃控制器：
/// 1. 依滑鼠 / 觸控位置，移動到 3x3 九宮格中對應格子的「中央」
/// 2. 位置被限制在九宮格範圍內
/// 3. 撞到掉落物（Trigger）時，發出 Caught 事件並銷毀該物品
/// 需要：Rigidbody(Kinematic) + Collider(IsTrigger)
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BasketController : MonoBehaviour
{
    /// <summary>接住物品時發出的事件。參數 true = 炸彈，false = 蘋果。</summary>
    public static event Action<bool> Caught;

    [Header("九宮格設定")]
    public float cellSize = 2f;
    public int gridSize = 3;
    public float planeY = 0f;

    [Header("移動")]
    public float moveSpeed = 18f;

    Camera cam;
    Vector3 target;

    void Start()
    {
        cam = Camera.main;
        target = transform.position;
    }

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.IsOver) return;

        if (cam != null && PointerInput.TryGetPosition(out Vector2 p))
        {
            Ray ray = cam.ScreenPointToRay(p);
            Plane stage = new Plane(Vector3.up, new Vector3(0f, planeY, 0f));
            if (stage.Raycast(ray, out float dist))
                target = SnapToCell(ray.GetPoint(dist));
        }

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
    }

    /// <summary>把世界座標吸附到最近的格子中央，並限制在九宮格範圍內。</summary>
    Vector3 SnapToCell(Vector3 world)
    {
        int half = gridSize / 2;
        int ix = Mathf.Clamp(Mathf.RoundToInt(world.x / cellSize), -half, half);
        int iz = Mathf.Clamp(Mathf.RoundToInt(world.z / cellSize), -half, half);
        return new Vector3(ix * cellSize, planeY, iz * cellSize);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Apple"))
        {
            Caught?.Invoke(false);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            Caught?.Invoke(true);
            Destroy(other.gameObject);
        }
    }
}

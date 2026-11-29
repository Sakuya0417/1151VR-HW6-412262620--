using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 掉落物（蘋果 / 炸彈）：由上往下掉落，掉出畫面（低於 killY）自動 Destroy。
/// 被籐籃接住的處理在 BasketController.OnTriggerEnter。
/// 另外會在地板上畫出「落點標記」：紅色＝蘋果、黑色＝炸彈，越接近地面標記越大，
/// 方便玩家判斷物品會掉在哪一格。
/// </summary>
public class FallingItem : MonoBehaviour
{
    public float speed = 5f;      // 由 ItemFactory 在生成時指定
    public float killY = -1.5f;   // 低於此高度＝掉出畫面
    public float spinSpeed = 90f; // 旋轉只是視覺效果

    [Header("落點標記")]
    public float markerY = 0.02f;
    public float markerFarSize = 0.4f;   // 剛生成時（離地面遠）
    public float markerNearSize = 1.1f;  // 接近地面時

    /// <summary>目前場上所有掉落物，供遊戲結束時一次清除。</summary>
    public static readonly List<FallingItem> Active = new List<FallingItem>();

    GameObject marker;
    float startY;

    void OnEnable()  { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    void Start()
    {
        startY = Mathf.Max(0.01f, transform.position.y);
        CreateMarker();
        UpdateMarker();
    }

    void Update()
    {
        transform.position += Vector3.down * speed * Time.deltaTime;
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        UpdateMarker();

        if (transform.position.y < killY)
            Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (marker != null) Destroy(marker);
    }

    void CreateMarker()
    {
        marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "LandingMarker";
        Destroy(marker.GetComponent<Collider>());

        var mr = marker.GetComponent<Renderer>();
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;

        var src = GetComponentInChildren<Renderer>();
        if (src != null)
        {
            var mat = new Material(src.sharedMaterial);
            mat.color = CompareTag("Bomb") ? new Color(0.05f, 0.05f, 0.05f) : new Color(1f, 0.25f, 0.25f);
            mr.sharedMaterial = mat;
        }
    }

    void UpdateMarker()
    {
        if (marker == null) return;
        float y = transform.position.y;
        marker.SetActive(y > 0.15f);
        float h = Mathf.Clamp01(y / startY);          // 1 = 剛生成, 0 = 落地
        float d = Mathf.Lerp(markerNearSize, markerFarSize, h);
        marker.transform.position = new Vector3(transform.position.x, markerY, transform.position.z);
        marker.transform.localScale = new Vector3(d, 0.01f, d);
    }

    public static void ClearAll()
    {
        for (int i = Active.Count - 1; i >= 0; i--)
            if (Active[i] != null) Destroy(Active[i].gameObject);
        Active.Clear();
    }
}

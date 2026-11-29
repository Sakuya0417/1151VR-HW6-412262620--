using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 導演（Director）：
/// - 倒數計時並更新 UI（Score / Time / Bombs）
/// - 接收籐籃的 Caught 事件更新分數、播放音效、累計炸彈數
/// - 接到 maxBombs 顆炸彈 → 出局；或時間到 → 結束
/// - 依剩餘時間調整難度（掉落速度、產生間隔、炸彈比例）
/// - 結束後停止遊戲，顯示結果，按 R / 點擊重新開始
/// </summary>
public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("遊戲設定")]
    public float gameTime = 60f;
    public int appleScore = 10;
    public int bombPenalty = 30;
    [Tooltip("接到幾顆炸彈就出局")]
    public int maxBombs = 3;

    [Header("UI")]
    public Text scoreText;
    public Text timerText;
    public Text bombText;
    public Text gameOverText;

    [Header("音效")]
    public AudioSource sfx;

    [Header("產生器")]
    public ItemFactory factory;

    [Header("難度曲線（開始 → 結束，線性內插）")]
    public bool useDifficultyRamp = true;
    public float startInterval = 1.0f;
    public float endInterval = 0.35f;
    public float startSpeed = 3.5f;
    public float endSpeed = 8f;
    [Range(0f, 1f)] public float startBombRate = 0.15f;
    [Range(0f, 1f)] public float endBombRate = 0.40f;

    public bool IsOver { get; private set; }

    float timeLeft;
    int score;
    int bombsHit;
    float overAt;

    void Awake() { Instance = this; }

    void OnEnable()  { BasketController.Caught += OnCaught; }
    void OnDisable() { BasketController.Caught -= OnCaught; }

    void Start()
    {
        timeLeft = gameTime;
        score = 0;
        bombsHit = 0;
        IsOver = false;
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        if (factory != null)
        {
            ApplyDifficulty(0f);
            factory.running = true;
        }
        RefreshUI();
    }

    void Update()
    {
        if (IsOver)
        {
            // 結束後 0.6 秒才接受重新開始，避免剛好的點擊直接跳過結算畫面
            if (Time.unscaledTime - overAt > 0.6f && PointerInput.RestartPressed())
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame("TIME'S UP!");
        }
        else if (useDifficultyRamp && factory != null)
        {
            ApplyDifficulty(1f - timeLeft / gameTime);
        }

        RefreshUI();
    }

    void ApplyDifficulty(float t)
    {
        t = Mathf.Clamp01(t);
        factory.interval = Mathf.Lerp(startInterval, endInterval, t);
        factory.speed    = Mathf.Lerp(startSpeed, endSpeed, t);
        factory.bombRate = Mathf.Lerp(startBombRate, endBombRate, t);
    }

    void OnCaught(bool isBomb)
    {
        if (IsOver) return;

        if (isBomb)
        {
            score -= bombPenalty;
            bombsHit++;
            Play(SoundFx.Bomb);
        }
        else
        {
            score += appleScore;
            Play(SoundFx.Apple);
        }

        RefreshUI();

        if (bombsHit >= maxBombs)
            EndGame("OUT!  " + maxBombs + " bombs");
    }

    void Play(AudioClip clip)
    {
        if (sfx != null && clip != null) sfx.PlayOneShot(clip);
    }

    void EndGame(string title)
    {
        IsOver = true;
        overAt = Time.unscaledTime;
        if (factory != null) factory.running = false;
        FallingItem.ClearAll();
        RefreshUI();

        if (gameOverText != null)
        {
            gameOverText.text = title + "\nScore: " + score + "\n\nClick / press R to restart";
            gameOverText.gameObject.SetActive(true);
        }
    }

    void RefreshUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
        if (bombText != null) bombText.text = "Bombs: " + bombsHit + " / " + maxBombs;
    }
}

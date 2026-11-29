# 1151VR-HW6-412262620-高梓皓

Unity 3D 小遊戲：**接蘋果、閃炸彈**。用滑鼠（或觸控）控制籐籃在 3×3 九宮格上移動，60 秒內接越多蘋果越好，接到炸彈會扣分。

- GitHub：https://github.com/Sakuya0417/1151VR-HW6-412262620--
- YouTube（操作示範影片）：https://youtu.be/NtGYd-dBF78

## 1. 專案截圖

| 遊戲中（蘋果、炸彈與落點標記） | 結算畫面（接滿 3 顆炸彈出局） |
|---|---|
| <img width="813" height="458" alt="image" src="https://github.com/user-attachments/assets/9b4d08f9-c641-4046-a239-3aa3673c2b38" />
 | <img width="813" height="458" alt="image" src="https://github.com/user-attachments/assets/0bf08334-53fc-4ead-b5ed-7837c0bd7894" />
 |


## 2. 操作方式

| 操作 | 說明 |
|---|---|
| 移動滑鼠 / 觸控 | 籐籃會吸附到游標所在的九宮格格子中央 |
| 接到 🍎 Apple | +10 分 |
| 接到 💣 Bomb | −30 分，並累計一次炸彈（畫面上方 `Bombs: n / 3`） |
| 接到 3 顆炸彈 | 出局，遊戲立刻結束 |
| 時間到 | 遊戲停止並顯示結算分數 |
| 音效 | 接到蘋果有清脆「叮」聲；接到炸彈有「轟」的爆炸聲 |
| 點擊 / 按 R | 重新開始 |

## 3. 製作流程

### 3.1 建立專案與場景
1. Unity Hub → New project → **3D** 模板，專案名稱 `1151VR-HW6-412262620-高梓皓`。
2. 場景 `Assets/Scenes/Main.unity`：
   - **3×3 舞台**：9 個 Cube（縮放 1.96×0.2×1.96，間距 2），兩種顏色交錯成棋盤。
   - **相機**：位置 (0, 10.5, −7)，看向 (0, 0, 0.5)，FOV 65。採偏俯視角度，舞台在畫面中較大，比較容易判斷掉落物會落在哪一格；生成點（高度 6.5）也都在畫面內。
   - **Directional Light**：旋轉 (50, −30, 0)，Shadow Type 設為 Soft Shadows，蘋果與籐籃都會在舞台上投影。
   - **籐籃**：用 Cube 組成底與四面牆（棕色）。

### 3.2 籐籃控制器 `BasketController.cs`
- 每幀把滑鼠 / 觸控的螢幕座標轉成射線，與 y=0 的平面求交點，得到舞台上的世界座標。
- 用 `Mathf.RoundToInt(x / cellSize)` 吸附到最近格子中央，再 `Mathf.Clamp(-1, 1)` 限制在九宮格範圍內。
- 以 `MoveTowards` 平滑移動。
- 籐籃掛 **Rigidbody（Is Kinematic）** 與 **BoxCollider（Is Trigger）**；`OnTriggerEnter` 判斷 Tag 後觸發靜態事件 `Caught(bool isBomb)` 並 Destroy 該物品。

### 3.3 掉落物（Apple / Bomb）
- Apple：紅色球體＋棕色蒂頭；Bomb：黑色球體＋灰色引信＋橘色火花（皆為 Unity 內建 Primitive 組成的 3D 模型）。
- 皆掛 **Rigidbody**（`useGravity = false`，由腳本控制速度）與 **SphereCollider（Is Trigger）**。
- 設定 Tag：`Apple`、`Bomb`。
- `FallingItem.cs`：每幀往下移動 `speed * Time.deltaTime`，`y < killY` 時 `Destroy(gameObject)`。
- **落點標記**：每個掉落物會在地板上投出一個圓形標記（蘋果紅色、炸彈黑色），位置跟著物品的 x、z，越接近地面標記越大，讓玩家一眼看出會掉在哪一格。物品被銷毀時標記一併移除。

### 3.4 Prefab 與產生器 `ItemFactory.cs`
- Apple、Bomb 各自存成 Prefab（`Assets/Prefabs/`）。
- Factory 每隔 `interval` 秒生成一個物件：從 9 個格子中隨機選一格，再加上 ±0.4 的隨機偏移，高度固定在 `spawnHeight = 8`。
- `Random.value < bombRate` 決定是炸彈還是蘋果。
- 可在 Inspector 調整的參數：**Interval / Speed / BombRate**。

### 3.5 UI 與導演 `GameDirector.cs`
- Canvas（Screen Space – Overlay，Scale With Screen Size 1920×1080）包含 `Score`（左上）、`Time`（右上）、`GameOver`（置中）三個 Text。
- Director 負責：
  - 倒數 60 秒並更新 UI；
  - 訂閱 `BasketController.Caught` 事件更新分數；
  - 時間到，或接到 3 顆炸彈（`maxBombs`）：停止 Factory、清除場上所有掉落物、顯示結算、等待重新開始；
  - 接到物品時播放音效（`SoundFx.cs` 以程式合成，不需音檔）：蘋果＝兩音「叮」，炸彈＝雜訊加低頻下滑的爆炸聲；
  - 依剩餘時間調整難度（見下一節）。

## 3.6 計分規則

| 事件 | 分數 | 其他效果 |
|---|---|---|
| 接到 🍎 蘋果 | **+10 分** | 播放「叮」聲 |
| 接到 💣 炸彈 | **−30 分** | 播放爆炸聲，炸彈數 +1；累計 3 顆即出局 |
| 沒接到（掉出畫面） | 不加分也不扣分 | 物件被清除 |

一顆炸彈的扣分是蘋果得分的 3 倍，所以接到炸彈的損失需要連續接 3 顆蘋果才能補回來。分數沒有下限，可以變成負分。

## 3.7 物件清除機制

場上的蘋果與炸彈會在以下三種情況被清除（`Destroy`），避免物件一直累積造成效能問題：

1. **被籐籃接住**：籐籃的 Trigger Collider 在 `OnTriggerEnter` 偵測到物件的 Tag（`Apple` 或 `Bomb`），先發出 `Caught` 事件通知 Director 加減分，再立刻 `Destroy` 該物件。
2. **掉出畫面**：`FallingItem` 每幀檢查高度，當 `y` 低於 `killY`（−1.5，也就是已經掉到舞台下方、看不到的位置）就自動 `Destroy`。
3. **遊戲結束**：時間到或接滿 3 顆炸彈時，Director 呼叫 `FallingItem.ClearAll()`，一次清除場上所有尚未落地的物件。

`FallingItem` 內部用一個 `Active` 清單記錄目前存在的物件（`OnEnable` 加入、`OnDisable` 移除），所以 `ClearAll()` 能一次找到全部。每個物件對應的落點標記也會在 `OnDestroy` 時一併刪除，不會殘留在地板上。

## 4. 挑戰：關卡設計（難度調整）

難度**隨時間線性上升**，前期讓玩家熟悉、後期越來越刺激。由 `GameDirector` 每幀依經過時間 `t = 0 → 1` 內插：

| 參數 | 開始（t=0） | 結束（t=1） | 為什麼這樣設計 |
|---|---|---|---|
| 物件掉落速度 `Speed` | 3.5 單位/秒 | 8 單位/秒 | 生成高度 6.5，速度 3.5 時約 1.9 秒落地、好反應；速度 8 時不到 1 秒，需要預判位置，後期壓迫感明顯。每顆另外隨機 ×0.9～1.15，避免節奏太規律。 |
| 產生間隔 `Interval` | 1.0 秒 | 0.35 秒 | 前期每秒 1 顆；後期每秒近 3 顆，場上同時會有多顆物品，必須在不同格子間快速切換。 |
| 炸彈比例 `BombRate` | 15% | 40% | 前期炸彈少，專心接蘋果；後期近一半是炸彈，不能再「看到就接」，要判斷哪些該閃。 |
| 計分 | 蘋果 +10 / 炸彈 −30 | — | 接 1 顆炸彈抵 3 顆蘋果，逼玩家在「貪心」與「保守」之間取捨。 |
| 炸彈出局 `Max Bombs` | 3 顆 | — | 接到 3 顆炸彈直接出局，後期炸彈比例高，一次失誤就會讓遊戲提早結束，增加緊張感。 |
| 籐籃移動速度 | 18 單位/秒 | — | 籐籃橫跨整個舞台約 0.3 秒，高速掉落時仍有機會補救，不至於「不可能」。 |

這些參數都在 `GameDirector` 的 Inspector 中以「開始值／結束值」暴露，可直接調整難度曲線；若取消勾選 `Use Difficulty Ramp`，則以 `ItemFactory` 上的固定值運作。

## 5. 專案結構

```
Assets/
 ├─ Editor/HW6SceneBuilder.cs   # 一鍵建立場景（選單 HW6 → Build Scene）
 ├─ Scenes/Main.unity
 ├─ Prefabs/Apple.prefab, Bomb.prefab
 ├─ Materials/
 └─ Scripts/
     ├─ BasketController.cs
     ├─ FallingItem.cs
     ├─ ItemFactory.cs
     ├─ GameDirector.cs
     ├─ ScreenshotTool.cs
     ├─ SoundFx.cs
     └─ PointerInput.cs
```

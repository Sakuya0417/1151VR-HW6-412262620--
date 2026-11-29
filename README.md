1151VR HW6：接蘋果、閃炸彈（Unity 3D）
姓名：高梓皓　　學號：412262620　　班級：資工四乙
遊戲簡介：用滑鼠（或觸控）控制籐籃在 3×3 九宮格上移動，60 秒內接越多蘋果越好；接到炸彈會扣分，接滿 3 顆炸彈即出局。
1. 專案截圖
 <img width="813" height="458" alt="image" src="https://github.com/user-attachments/assets/8ad6c868-b398-49df-899d-e92c45bdd1df" />

圖 1　遊戲進行中：蘋果、炸彈由上往下掉，地板上的紅／黑圓點是落點標記
 <img width="813" height="458" alt="image" src="https://github.com/user-attachments/assets/3fdad08d-5cb5-4ce1-8951-dd35cbad6d64" />

圖 2　結算畫面：接滿 3 顆炸彈出局（時間到時顯示 TIME'S UP!）
2. GitHub 連結
https://github.com/Sakuya0417/1151VR-HW6-412262620--
3. YouTube 連結
https://youtu.be/NtGYd-dBF78
4. 製作流程與相關操作
4.1 遊戲操作方式
操作	說明
移動滑鼠／觸控	籐籃會吸附到游標所在的九宮格格子中央
接到蘋果	+10 分，播放「叮」聲
接到炸彈	−30 分，播放爆炸聲，炸彈數 +1（畫面上方 Bombs: n / 3）
接到 3 顆炸彈	出局，遊戲立刻結束
時間到（60 秒）	遊戲停止並顯示結算分數
點擊／按 R	遊戲結束後重新開始

4.2 建立專案與場景
•	Unity Hub → New project → 3D（URP）模板，Editor 版本 6000.6.4f1，專案名稱 1151VR-HW6-412262620。
•	3×3 舞台：9 個 Cube（縮放 1.96×0.2×1.96，間距 2），兩種顏色交錯成棋盤。
•	相機：位置 (0, 10.5, −7)，看向 (0, 0, 0.5)，FOV 65。採偏俯視角度，比較容易判斷掉落物落在哪一格。
•	Directional Light：旋轉 (50, −30, 0)，Shadow Type 設為 Soft Shadows，蘋果與籐籃會在舞台上投影。
•	籐籃：用 Cube 組成底與四面牆（棕色），掛 Rigidbody（Is Kinematic）與 BoxCollider（Is Trigger）。
•	為了能重複建立場景，寫了編輯器工具 HW6SceneBuilder.cs，選單 HW6 → Build Scene 即可一鍵建立 Tag、材質、Prefab、舞台、相機、燈光、UI 與 Director。
4.3 籐籃控制器 BasketController.cs
•	每幀把滑鼠／觸控的螢幕座標轉成射線，與 y=0 平面求交點，得到舞台上的世界座標。
•	用 Mathf.RoundToInt(x / cellSize) 吸附到最近格子中央，再 Mathf.Clamp(-1, 1) 限制在九宮格範圍內；以 MoveTowards 平滑移動。
•	OnTriggerEnter 依 Tag 判斷 Apple 或 Bomb，發出 Caught 事件通知 Director，再銷毀該物件。
4.4 掉落物（Apple／Bomb）
•	Apple：紅色球體加棕色蒂頭；Bomb：黑色球體加灰色引信與橘色火花（皆為 Unity 內建 Primitive 組成的 3D 模型）。
•	皆掛 Rigidbody（useGravity = false，由腳本控制速度）與 SphereCollider（Is Trigger），並設定 Tag：Apple、Bomb。
•	FallingItem.cs：每幀往下移動 speed × Time.deltaTime，y 低於 killY（−1.5）時 Destroy。
•	落點標記：每個掉落物在地板上投出圓形標記（蘋果紅、炸彈黑），越接近地面越大，讓玩家一眼看出會掉在哪一格。
4.5 Prefab 與產生器 ItemFactory.cs
•	Apple、Bomb 各自存成 Prefab（Assets/Prefabs）。
•	每隔 interval 秒生成一個物件：從 9 格中隨機選一格，加上 ±0.4 的隨機偏移，高度 6.5；Random.value < bombRate 決定生成炸彈或蘋果。
•	可在 Inspector 調整的參數：Interval（產生間隔）、Speed（掉落速度）、BombRate（炸彈機率）。
4.6 UI 與導演 GameDirector.cs
•	Canvas（Screen Space – Overlay）包含 Score、Time、Bombs 與 GameOver 文字。
•	Director 負責倒數 60 秒並更新 UI；訂閱籐籃的 Caught 事件更新分數與炸彈數；依剩餘時間調整難度；時間到或接滿 3 顆炸彈時停止遊戲、顯示結算。
•	SoundFx.cs 以程式合成音效，不需音檔：蘋果為兩音「叮」，炸彈為雜訊加低頻下滑的爆炸聲。
4.7 計分規則
事件	分數	其他效果
接到蘋果	+10 分	播放「叮」聲
接到炸彈	−30 分	播放爆炸聲，炸彈數 +1；累計 3 顆即出局
沒接到（掉出畫面）	不加分不扣分	物件被清除
一顆炸彈的扣分是蘋果得分的 3 倍，需連續接 3 顆蘋果才能補回；分數沒有下限，可以變成負分。
4.8 物件清除機制
•	被籐籃接住：OnTriggerEnter 依 Tag 判斷後，先發出 Caught 事件讓 Director 加減分，再立刻 Destroy 該物件。
•	掉出畫面：FallingItem 每幀檢查高度，低於 killY 就自動 Destroy。
•	遊戲結束：Director 呼叫 FallingItem.ClearAll()，一次清除場上所有物件；此功能靠 Active 清單（OnEnable 加入、OnDisable 移除）記錄現有物件。
•	每個物件的落點標記會在 OnDestroy 時一併刪除，不會殘留在地板上。
5. 挑戰：關卡設計（難度調整）
難度隨時間線性上升：前期讓玩家熟悉操作，後期越來越刺激。由 GameDirector 依經過時間在「開始值」與「結束值」之間內插，參數皆可在 Inspector 調整。
參數	開始	結束	為什麼這樣設計
掉落速度 Speed	3.5	8	生成高度 6.5，速度 3.5 時約 1.9 秒落地、好反應；速度 8 時不到 1 秒，需要預判位置。每顆另外隨機 ×0.9～1.15，避免節奏太規律。
產生間隔 Interval	1.0 秒	0.35 秒	前期每秒 1 顆；後期每秒近 3 顆，場上同時有多顆物品，必須在不同格子間快速切換。
炸彈比例 BombRate	15%	40%	前期專心接蘋果；後期近一半是炸彈，必須判斷哪些該閃，不能看到就接。
計分	蘋果 +10	炸彈 −30	接 1 顆炸彈抵 3 顆蘋果，逼玩家在貪心與保守之間取捨。
炸彈出局 Max Bombs	3 顆	—	後期炸彈比例高，一次失誤就可能提早結束，增加緊張感。
籐籃移動速度	18 單位/秒	—	橫跨整個舞台約 0.3 秒，高速掉落時仍有機會補救，不至於不可能。

6. 專案結構
檔案	用途
Assets/Scripts/BasketController.cs	籐籃移動、吸附九宮格、接物件事件
Assets/Scripts/FallingItem.cs	掉落、出界銷毀、落點標記、清除清單
Assets/Scripts/ItemFactory.cs	定時隨機生成蘋果／炸彈
Assets/Scripts/GameDirector.cs	計時、計分、UI、難度曲線、結束流程
Assets/Scripts/SoundFx.cs	程式合成音效
Assets/Scripts/PointerInput.cs	統一處理滑鼠／觸控輸入
Assets/Scripts/ScreenshotTool.cs	按 F9 截圖（繳交用）
Assets/Editor/HW6SceneBuilder.cs	一鍵建立場景


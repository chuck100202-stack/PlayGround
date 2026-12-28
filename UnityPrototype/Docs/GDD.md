# Neon Vice: Mobile — 核心 GDD / 技術藍圖

## 1. 引擎與技術選型

| 項目 | Unity 2022/6 LTS（URP） | Unreal Engine 5 Mobile |
|---|---|---|
| 優勢 | C# 開發效率高；小型團隊資源豐富；URP 易控制 Draw Call；iOS/Android 建置成熟；記憶體與套件取向可預測 | 高階視覺工具、Nanite/Lumen 理念、藍圖快速驗證、美術工作流強 |
| 手機成本 | 可停用高成本後效，低多邊形＋烘焙光易達成；Asset Bundles/Addressables 成熟 | UE Mobile 若使用 Nanite/Lumen 必須嚴格降級；藍圖與大型引擎二進位包體較重 |
| 團隊風險 | 專案內可用慣例明確，適合一人至中小型團隊 | 美術與技術門檻較高，熱修與包體工作量較大 |
| 推薦 | **Unity URP**：最適合獨立開發者與小團隊，效能、迭代速度、C# 架構與手機包體更可控 |

設定：**Target 60 FPS、低階行動裝置 30 FPS**；渲染解析度 0.75～1.0 DPR，陰影 1024/2048，主相機反射停用，後處理僅夜間 Bloom、Hue、Vignette。

## 2. 系統架構

```text
GameManager
 ├─ TimeWeatherManager（晝夜、暴雨、霧）
 ├─ WorldStreamingManager（Addressables 區塊加載）
 ├─ CharacterManager（RICO／MAYA 雙主角切換）
 ├─ VehiclePool（150m 回收/生成）
 ├─ WantedManager（1～5 星、視線、冷卻）
 ├─ PoliceDirector（巡邏／路障／SWAT 派遣）
 └─ MobileInputController
       ├─ OnFootController
       ├─ VehicleController
       ├─ CombatController
       └─ UIController

AI
 ├─ NPCFSM（Walk / Flee / Panic / Retaliate）
 ├─ PoliceAI（Investigate / Pursue / Blockade）
 └─ CompanionAI（Follow / Hold Position）
```

建議資料夾：

```text
Assets/
  Scripts/ Core/ Managers/ Input/ Controllers/ AI/ Vehicles/ Combat/ UI/
  Prefabs/ Characters/ Vehicles/ Police/ Props/
  Scenes/ Boot/ TestBlock/ World/
  Addressables/ District01/ District02/ StreamingData/
  Art/ Materials/ Textures/ Lightmaps/ LOD/
  Audio/ Music/ SFX/ Radio/
```

## 3. 核心實作對應

- `PlayerController.cs`：步行與駕駛狀態切換、車上同步。
- `VehicleController.cs`：WheelCollider、油門、轉向、煞車、手煞車。
- `VehiclePool.cs`：依 150m 半徑生成，離場回收至 Queue。
- 本次瀏覽器原型：一條街區、可上下車、角色切換、通緝警車追逐、晝夜效果與手機按鈕。

## 4. 三個月 MVP 路線圖

### 第 1 週：垂直切片與專案底座
- 建立 URP 60 FPS 基礎場景；移動、第三人稱相機、手機虛擬搖桿。
- 完成地圖區塊、碰撞、單一街區與車輛 Prefab。
- 建立 Manager、池與 Addressables 骨架。

### 第 2～4 週：載具與移動
- WheelCollider 基礎車、摩托骨架、撞擊、車損；可上/下車。
- 加入攝影機切換、電台插槽、車門互動和簡易車輛池。
- 抓出低階手機效能瓶頸；建立 30/60 FPS Profile 基準。

### 第 5～6 週：警察與犯罪
- 1～5 星模型：失控行為、視線冷卻、逃脫後降星。
- 巡邏、追逐、路障、警車生成；簡易路點導航。
- 犯罪行為：搶車、攻擊、破壞；無需完整任務劇情。

### 第 7～8 週：UI/UX 與手機操作
- 雷達、血量、護甲、通緝星、武器、動態按鈕。
- 支援觸控防誤觸、移動端自動瞄準和各狀態 Action 按鈕。
- 可重看簡易操作教學，加入行動裝置安全區域。

### 第 9～10 週：世界感與壓力測試
- NPC/交通池、行人躲避、槍聲逃跑；150m 激活半徑。
- 區塊串流、LOD、烘焙光、霧、晝夜與暴雨材質切換。
- 目標：每區塊最多 20 行人、12 輛車，嚴格回收。

### 第 11～12 週：垂直切片驗收
- 完成一條街區 + 可搶車 + 基礎警察追逐完整循環。
- iOS/Android 建置；蒐集幀率、記憶體與熱量數據。
- 修復崩潰、必現瓶頸與操作問題，凍結 MVP 內容範圍。

## 5. 效能門檻

- Target: 60 FPS 於中階機，低階機 30 FPS。
- Draw Calls ≤ 300（中階）；透明物件單獨批次。
- 每幀活躍 NPC ≤ 40；車輛 ≤ 30；警察 ≤ 10。
- 靜態批次、GPU Instancing、共享材質、LOD0/1/2、烘焙光貼圖優先。
- 不使用硬體高階功能如完整 Nanite/Lumen；Bloom 夜間可限制屏幕解析度。

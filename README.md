
# 1151VR-HW7-414262349-Chen-ChiaEn

## NEON CATCH - 3D 金幣接接樂

## 一、遊戲介紹

本專案使用 Unity 製作 3D 錢幣收集遊戲。

玩家透過左右移動角色，接住從畫面上方
隨機掉落的金幣、銀幣與銅幣，
目標是在限定時間內收集最多金錢。

遊戲預計採用科幻霓虹科技風格。

## 二、遊戲操作

- A / 左方向鍵：向左移動
- D / 右方向鍵：向右移動
- 手機觸控：按住螢幕左側或右側

手機觸控功能尚待實機測試。

## 三、錢幣種類

| 種類 | 金額 | 出現機率 |
| --- | --- | --- |
| 金幣 | 1000 元 | 10% |
| 銀幣 | 100 元 | 30% |
| 銅幣 | 10 元 | 60% |

## 四、製作流程

### 1. 建立 3D 專案與場景

建立地面、角色及攝影機，
並設定 iPhone 16 Plus 橫向畫面比例。

### 2. 角色移動

使用 PlayerController.cs 控制角色左右移動，
並利用 Mathf.Clamp() 限制角色移動範圍。

### 3. 錢幣掉落

建立金幣、銀幣與銅幣的 3D 模型，
透過 CoinController.cs 控制掉落速度及金額。

錢幣掉出畫面後使用 Destroy() 刪除。

### 4. 碰撞偵測

使用 Collider、Rigidbody 及 OnTriggerEnter()
偵測角色是否接住錢幣。

接住錢幣後刪除物件。

### 5. Prefab 與 Factory

將三種錢幣製作成 Prefab，
使用 CoinFactory.cs 隨機產生掉落物。

可透過 Inspector 調整以下參數：

- Interval：產生間隔
- Speed：掉落速度
- Rate：出現機率

### 6. UI 介面

使用 Canvas 與 TextMeshPro 建立
Money 與 Timer 顯示介面。

### 7. Director 導演腳本

尚未完成，預計加入金額累計、
倒數計時及遊戲結束功能。

## 五、程式架構

| 腳本 | 功能 |
| --- | --- |
| PlayerController.cs | 角色移動及碰撞偵測 |
| CoinController.cs | 錢幣掉落及刪除 |
| CoinFactory.cs | 隨機產生錢幣 |
| GameDirector.cs | 計分及時間管理（待完成） |

## 六、專案截圖

待補充。

## 七、影片展示

YouTube：待補充。

## 八、製作進度

- [x] 建立 Unity 3D 專案
- [x] 建立 3D 角色
- [x] 角色移動
- [x] 三種錢幣
- [x] 錢幣掉落
- [x] 碰撞偵測
- [x] Prefab
- [x] Factory
- [x] Money UI
- [x] Timer UI
- [ ] GameDirector
- [ ] 遊戲結束功能
- [ ] 科技風場景美化
- [ ] 手機實機測試
- [ ] YouTube 影片
- [ ] 作業繳交文件

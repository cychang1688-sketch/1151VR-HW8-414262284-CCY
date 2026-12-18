# 1151VR-HW8-414262284-張智瑜

## 專案截圖
![專案截圖](1151VR-HW8-414262284-張智瑜.png)

## GitHub 連結
https://github.com/cychang1688-sketch/1151VR-HW8-414262284-CCY.git

## YouTube 連結
https://youtu.be/b1_znhHbXIc

## 專案說明
本次作業使用 Unity 6000.6.0f1 製作基於 Physics 的 2D 雲朵跳躍遊戲。玩家貓咪加入 Rigidbody2D，Gravity Scale 設為 3，使用 CircleCollider2D 與雲朵的 BoxCollider2D 碰撞。按左右方向鍵或 A、D 移動，按 Space 透過 AddForce 跳躍，角色依方向設定 localScale.x 為正負 1。使用 cat_walk1、cat_walk2、cat_walk3 建立 Walk Animation Clip，由 Animator Controller 在移動時播放。雲朵加入 PlatformEffector2D，角色能向上穿過平台再落地站穩。相機的 Y 座標同步跟隨角色上升。最上方旗子使用 Trigger，PlayerController 偵測碰撞後切換到 ClearScene。點擊或觸控過關畫面可回到 GameScene 再玩一次。在 Unity Hub 加入專案根目錄，開啟 Assets/Scenes/GameScene.unity 並按 Play。

### Physics 與關卡設定
移動速度為每秒 4.5 單位，跳躍使用向上 12.3 的 Impulse 力量，僅在落地時允許起跳。相鄰雲朵高差為 1.65 單位，共六次向上跳躍到達終點。掉落過低會重新載入遊戲，按 R 也可重玩，畫面上的左右與 JUMP 按鈕支援觸控操作。

# BlackHoleCharge 
制作環境：unity 6000.0.43f1
## 概要
「エネルギーを吸収し、攻撃として放出する」ことを軸にした 3D アクションゲームです。  
敵やギミックからエネルギーを吸収し、それをチャージして放出することで戦う  
“吸収と放出のループ” を特徴としたアクション性の高いミニゲームです。

## 実装要素
### ● 全体
- 物理エンジンとコライダーを使用しない独自衝突判定
- ゲームサイクル（開始 → プレイ → リザルト）
- カメラ制御（追従・角度調整）
- 敵ウェーブ管理
- UI（ゲージ、HP、スキル選択UI）
### ● エネミー・プレイヤー共通処理
- 無敵時間処理
- エフェクト管理（出現、ダメージ、死亡時など）
- ノックバック処理（衝突・被弾での後退）
### ● プレイヤー関連
- プレイヤー操作（移動・攻撃）
- 攻撃種類の切り替えシステム
- ゲージを消費する攻撃（2種類）
### ● エネミー関連
- 敵が生成する “吸い込まれるオブジェクト” の制御
- 敵の移動パターンと攻撃行動
### ● ブラックホール関連
- ブラックホール発動によるエネルギー吸収

  
## スクリプト概要
<pre>
Scripts/
├── Character/
│   ├── CharacterBase.cs         # プレイヤー・敵共通の基底クラス（移動・重力・被弾・ノックバックなど）
│   │
│   ├── Player/
│   │   ├── PlayerCharacter.cs   # プレイヤー操作・移動・攻撃・ゲージ管理
│   │   └── AttackController.cs  # 攻撃の種類管理・切替
│   │
│   └── Enemy/
│       ├── EnemyCharacter.cs    # 敵共通の基底クラス（HP・移動・被弾処理）
│       ├── Enemy_Mover.cs       # 凡庸型エネミーの行動パターン
│       └── EnemyDashAttacker.cs # 突進型エネミーの独自AI
│
├── Manager/
│   ├── CollisionManager.cs       # キャラクター・攻撃・吸引オブジェクトの衝突管理
│   ├── GaugeManager.cs           # HPゲージ・吸収ゲージ管理
│   ├── ManagersRoot.cs           # 全マネージャーの統括（シングルトン管理）
│   ├── SceneLoadManager.cs       # 画面遷移管理
│   ├── UIManager.cs              # UI表示・切替管理
│   └── WaveManager.cs            # 敵ウェーブ生成管理
│
├── Object/
│   ├── AttackEnergyBall.cs       # エナジーボール攻撃処理
│   ├── AttackObjectBase.cs       # 攻撃オブジェクト共通基底クラス
│   ├── BlackHole.cs              # ブラックホール吸引・ゲージ上昇処理
│   ├── RotatingSword.cs          # 回転剣オブジェクト
│   ├── SuctionEnergyObject.cs    # プレイヤーが吸収できるエネルギーオブジェクト
│   └── SuctionObjectBase.cs      # 吸引オブジェクト共通基底
│
├── AttackUi.cs                   # 攻撃UI表示関連
├── ChangeUIToParallelogram.cs    # UI形状変換処理
├── ColliderVisualizer.cs         # 当たり判定可視化
├── FollowCamera.cs               # カメラ追従処理
├── GroundController.cs           # 地面接地判定
├── HitController.cs              # 衝突判定処理（Sphere/Box判定など）
└── PauseMenu.cs                  # 一時停止メニュー管理
</pre>

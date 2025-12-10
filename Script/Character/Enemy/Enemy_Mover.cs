using UnityEngine;

// ==========================================
// Enemy_Mover: EnemyCharacter の派生クラス
// 機能:
// - 敵の基本移動を担当するシンプルな行動AI
// - 落下判定 / 無敵時間 / 重力適用を毎フレーム処理
// - 状態(Moving / Hit)に応じて移動・停止を切り替える
// ==========================================
public class Enemy_Mover : EnemyCharacter
{
    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. FallCharacter() で落下チェック・消滅判定
    // 2. InvincibleCoroutine() で無敵時間を進行
    // 3. ApplyGravity() で重力を適用
    // 4. 状態に応じて行動を切り替え
    //    - Moving: プレイヤーの方向を見る + 前進移動
    //    - Hit: ノックバック中 → 追加行動なし（重力は適用）
    // ==========================================
    void Update()
    {
        // 落下処理（穴落ち時の消滅等を含む）
        FallCharacter();

        // 無敵時間管理
        InvincibleCoroutine();

        // 重力適用（地上/空中問わず毎フレーム実行）
        ApplyGravity(gravity);

        switch (currentState)
        {
            case EnemyState.Moving:
                // プレイヤー方向へ身体を向ける
                FaceTarget();

                // 前進移動（EnemyCharacter 共通ロジック）
                MoveEnemy();
                break;

            case EnemyState.Hit:
                // ノックバック状態 → MoveEnemy はしない
                break;
        }
    }
}

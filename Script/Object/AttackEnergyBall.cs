using UnityEngine;

// ==========================================
// エナジーボール攻撃クラス（AttackObjectBase 継承）
// 機能:
// - プレイヤーから発射される前方飛行型の攻撃
// - 初速ベクトルによる Rigidbody 非使用の手動移動
// - チャージ量に応じて攻撃力を強化
// - 一定時間経過で自壊
// ==========================================
public class AttackEnergyBall : AttackObjectBase
{
    private Vector3 velocity = Vector3.zero; // 移動速度ベクトル
    public float DestroyTime = 0f;           // 存在時間タイマー

    // ==========================================
    // SetInitialVelocity(Vector3 initialVelocity)
    // 流れ:
    // 1. 発射初速を velocity に設定
    // ==========================================
    public void SetInitialVelocity(Vector3 initialVelocity)
    {
        velocity = initialVelocity;
    }

    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. velocity が有効なら transform.position に加算して移動
    // 2. DestroyTime を経過時間で加算
    // 3. DestroyTime が 6 秒を超えると自壊
    // ==========================================
    void Update()
    {
        // --- ① 手動移動処理 ---
        if (velocity.magnitude > 0.01f)
        {
            transform.position += velocity * Time.deltaTime;
        }

        // --- ② 生存時間計測 ---
        DestroyTime += Time.deltaTime;

        // --- ③ 一定時間で破棄 ---
        if (DestroyTime >= 6f)
        {
            Destroy(gameObject);
        }
    }

    // ==========================================
    // Attackplus(float chargeRatio)
    // 流れ:
    // 1. チャージ量（chargeRatio）を攻撃力に加算
    //    ※ chargeRatio は 0～チャージ最大値想定
    // ==========================================
    public void Attackplus(float chargeRatio)
    {
        BaseDamage += (int)chargeRatio;
    }
}

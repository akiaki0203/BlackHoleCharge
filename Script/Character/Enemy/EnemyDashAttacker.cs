using UnityEngine;

// ==========================================
// EnemyDashAttacker: 突進型敵キャラクター
// 機能:
// - プレイヤー追尾（MoveEnemy）
// - チャージ → 突進攻撃の二段階行動
// - 攻撃チャージエフェクトの生成 / 破棄
// - 空中ノックバック中の突進キャンセル対応
// - 攻撃完了後の攻撃間隔リセット
// ==========================================
public class EnemyDashAttacker : EnemyCharacter
{
    [Header("1エフェクト関連")]
    [SerializeField] private GameObject chargeEffectPrefab; // 突進チャージ時のエフェクト
    private GameObject currentChargeEffect;                 // 生成中のエフェクト

    [Header("攻撃タイミング")]
    private float attackTime = 0f;           // 攻撃間隔用タイマー
    private float attackInterval = 0f;       // 次の攻撃開始までの時間
    [SerializeField] private float attackIntervalMin = 5f; // 攻撃間隔・最小
    [SerializeField] private float attackIntervalMax = 7f; // 攻撃間隔・最大

    [Header("チャージ関連")]
    private float attackChargeTime = 0f;            // チャージ経過時間
    [SerializeField] private float attackChargeInterval = 2f; // チャージ完了必要時間

    [Header("突進設定")]
    [SerializeField] private float dashSpeed = 15f;     // 突進速度
    [SerializeField] private float dashDuration = 0.6f; // 突進持続時間

    private bool isDashing = false; // 突進中フラグ
    private float dashTimer = 0f;   // 突進経過時間

    // ==========================================
    // Start(): 初期処理
    // 流れ:
    // 1. EnemyCharacter の Start() を呼び、共通セットアップ実行
    // 2. 攻撃間隔をランダム設定（初回攻撃タイミング用）
    // ==========================================
    protected override void Start()
    {
        base.Start();
        attackInterval = Random.Range(attackIntervalMin, attackIntervalMax);
    }

    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. 落下処理・無敵時間処理・重力適用
    // 2. 状態ごとに分岐（Moving: 追尾 + 攻撃 / Hit: 待機）
    // ==========================================
    void Update()
    {
        FallCharacter();
        InvincibleCoroutine();
        ApplyGravity(gravity);

        switch (currentState)
        {
            case EnemyState.Moving:
                FaceTarget();     // プレイヤー方向を見る
                EnemyAttack();    // 攻撃処理
                break;

            case EnemyState.Hit:
                break;
        }
    }

    // ==========================================
    // EnemyAttack(): チャージ攻撃（突進）ロジック
    // 流れ:
    // 1. 空中ノックバック中(hasAir) に突進していたら即キャンセルし後退
    // 2. 突進中 → 前方移動 & 時間経過で終了
    // 3. 攻撃間隔に到達 → チャージ開始
    // 4. チャージ完了 → 突進開始 / エフェクト削除 / エネルギー生成
    // 5. チャージ中でもない場合は追尾移動（MoveEnemy）
    // ==========================================
    private void EnemyAttack()
    {
        // ------------------------------------------
        // ① 空中ノックバック中かつ突進中 → キャンセルして後退
        // ------------------------------------------
        if (hasAir && isDashing)
        {
            isDashing = false;
            dashTimer = 0f;

            // ノックバック中に突進し続けると不自然なため後方へ少し移動
            transform.position -= transform.forward * dashSpeed * 2f * Time.deltaTime;
            return;
        }

        // ------------------------------------------
        // ② 突進中の処理
        // ------------------------------------------
        if (isDashing)
        {
            dashTimer += Time.deltaTime;
            transform.position += transform.forward * dashSpeed * Time.deltaTime;

            // 突進終了
            if (dashTimer >= dashDuration)
            {
                isDashing = false;
                dashTimer = 0f;

                // 次回の攻撃間隔を設定
                attackInterval = Random.Range(attackIntervalMin, attackIntervalMax);
            }
            return;
        }

        // ------------------------------------------
        // ③ 通常時：攻撃間隔タイマー更新
        // ------------------------------------------
        attackTime += Time.deltaTime;

        if (attackTime >= attackInterval)
        {
            // --------------------------
            // チャージエフェクト生成
            // --------------------------
            if (chargeEffectPrefab != null && currentChargeEffect == null)
            {
                currentChargeEffect = Instantiate(
                    chargeEffectPrefab,
                    transform.position,
                    Quaternion.identity,
                    transform
                );
            }

            // --------------------------
            // チャージ時間蓄積
            // --------------------------
            attackChargeTime += Time.deltaTime;

            // --------------------------
            // チャージ完了 → 突進開始
            // --------------------------
            if (attackChargeTime >= attackChargeInterval)
            {
                isDashing = true;
                attackChargeTime = 0f;
                attackTime = 0f;

                // エフェクト破棄
                if (currentChargeEffect != null)
                {
                    Destroy(currentChargeEffect);
                    currentChargeEffect = null;
                }

                // 安全オブジェクト（エネルギー）の生成
                SpawnSafeObject();
            }
        }
        else
        {
            // ------------------------------------------
            // ④ 攻撃準備中でない → 通常追尾移動
            // ------------------------------------------
            MoveEnemy();
        }
    }
}

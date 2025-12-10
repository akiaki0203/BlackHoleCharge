using UnityEngine;
using System.Collections;


// ==========================================
// CharacterBase: キャラクター基底クラス
// 機能:
// - 移動 / 重力挙動 の管理
// - 接地判定処理
// - ダメージ / ノックバック処理
// - 無敵時間処理
// - 被弾/死亡エフェクト再生
// - CollisionManager との連携登録
// ==========================================
public class CharacterBase : MonoBehaviour
{
    [Header("エフェクト関連")]
    [SerializeField] private GameObject slashEffectPrefab;     // 被弾時エフェクト
    [SerializeField] private GameObject destroyEffectPrefab;   // 消滅エフェクト（未使用だが確保）

    [Header("ステータス")]
    public int Hp = 0;                                         // 現在HP

    [Header("物理挙動")]
    public float collisionRadius = 0.5f;     // 当たり判定半径
    [SerializeField] protected float gravity = -20f;           // 重力加速度
    [SerializeField] protected float fallDestroyHeight = -10f; // この高さ以下で自動消滅
    [SerializeField] protected float groundOffset = 1f;        // 接地位置補正

    [Header("無敵時間")]
    [SerializeField] private float invincibleDuration = 0.5f;  // 被弾後の無敵時間

    protected bool isKnockback = false;   // ノックバック中
    public bool hasAir;                   // 空中状態フラグ
    protected float verticalVelocity = 0f; // 現在の縦方向速度

    public bool HasAir => hasAir;
    public bool IsGrounded { get; protected set; }

    private bool isInvincible = false;    // 無敵時間中フラグ

    public static CollisionManager Instance { get; private set; }


    // ==========================================
    // OnEnable(): キャラクター生成時に CollisionManager へ登録
    // 流れ:
    // 1. CollisionManager が生成されるまで待機
    // 2. 登録可能になったら RegisterCharacter(this)
    // ==========================================
    private void OnEnable()
    {
        StartCoroutine(WaitAndRegister());
    }

    private IEnumerator WaitAndRegister()
    {
        while (CollisionManager.Instance == null)
            yield return null;

        CollisionManager.Instance.RegisterCharacter(this);
    }

    // ==========================================
    // OnDisable(): キャラクター破棄時の登録解除
    // ==========================================
    private void OnDisable()
    {
        CollisionManager.Instance?.UnregisterCharacter(this);
    }


    // ==========================================
    // UpdateCharacter(): 毎フレーム処理
    // ※派生クラスで自由に実装
    // ==========================================
    public virtual void UpdateCharacter() { }


    // ==========================================
    // GetPosition(): 座標取得
    // ==========================================
    public Vector3 GetPosition() => transform.position;


    // ==========================================
    // GetcollisionRadius(): 当たり判定半径取得
    // ==========================================
    public float GetcollisionRadius() => collisionRadius;


    // ==========================================
    // FallCharacter(): 規定高さ以下に落下時の処理
    // 流れ:
    // 1. Player の場合はゲームオーバーを通知
    // 2. キャラクター本体を Destroy()
    // ==========================================
    protected void FallCharacter()
    {
        if (transform.position.y <= fallDestroyHeight)
        {
            if (gameObject.tag == "Player")
            {
                SceneLoadManager.Instance?.SetGameOverFlag(true);
            }
            Destroy(gameObject);
        }
    }


    // ==========================================
    // SetGrounded(bool grounded): 接地状態更新
    // 流れ:
    // 1. 上昇中なら強制的に空中扱い
    // 2. 接地した瞬間: 縦速度リセット + 座標補正
    // 3. 空中に移行した瞬間: hasAir を更新
    // ==========================================
    public virtual void SetGrounded(bool grounded)
    {
        // 上昇中は絶対に接地扱いにしない
        if (verticalVelocity > 0f)
        {
            IsGrounded = false;
            hasAir = true;
            return;
        }

        // 着地した瞬間
        if (grounded && hasAir)
        {
            verticalVelocity = 0f;
            hasAir = false;

            GroundController ground = CollisionManager.Instance.ground;
            float groundTop = ground.GetPosition().y + (ground.GetSize().y * groundOffset);

            transform.position = new Vector3(
                transform.position.x,
                groundTop,
                transform.position.z
            );
        }

        // 空中に移行した瞬間
        else if (!grounded && !hasAir)
        {
            hasAir = true;
        }

        IsGrounded = grounded;
    }


    // ==========================================
    // ApplyGravity(): 重力処理
    // 流れ:
    // 1. ノックバック中は重力を適用しない
    // 2. 空中状態なら verticalVelocity を加算
    // 3. Y座標へ反映
    // ==========================================
    public void ApplyGravity(float gravity)
    {
        if (isKnockback) return;

        if (!IsGrounded)
        {
            hasAir = true;
            verticalVelocity += gravity * Time.deltaTime;
        }

        transform.position += new Vector3(0f, verticalVelocity * Time.deltaTime, 0f);
    }



    // ==========================================
    // OnHit(AttackObjectBase attack): 攻撃オブジェクトからの被ダメージ処理
    // 流れ:
    // 1. 無敵中なら何もしない
    // 2. 被ダメージ → 無敵時間開始
    // 3. ノックバック開始
    // 4. 被弾アニメーション
    // 5. エフェクト再生
    // 6. Hp <= 0 なら Die()
    // ==========================================
    public virtual void OnHit(AttackObjectBase attack)
    {
        if (!isInvincible)
        {
            Debug.Log($"{name} は {attack.name} によってダメージを受けた！");

            StartCoroutine(InvincibleCoroutine());
            Hp -= (int)attack.BaseDamage;

            Vector3 knockbackDir = (transform.position - attack.transform.position).normalized;
            StartCoroutine(KnockbackRoutine(knockbackDir));

            HitAnimation();
            PlayEffect(slashEffectPrefab);

            if (Hp <= 0) Die();
        }
    }


    // ==========================================
    // OnHit(CharacterBase other): キャラクター接触時ダメージ処理
    // 流れ:
    // 1. 無敵中なら処理なし
    // 2. ダメージ → ノックバック → エフェクト
    // 3. Player の場合: HPゲージ使用
    // 4. Hp <=0 の場合: Player → GameOver / Enemy → 消滅
    // ==========================================
    public virtual void OnHit(CharacterBase other)
    {
        if (!isInvincible)
        {
            Debug.Log($"{name} は {other.name} と接触してダメージを受けた！");

            StartCoroutine(InvincibleCoroutine());
            Hp -= 1;

            Vector3 knockbackDir = (transform.position - other.transform.position).normalized;
            StartCoroutine(KnockbackRoutine(knockbackDir));

            HitAnimation();
            PlayEffect(slashEffectPrefab);

            PlayerCharacter playerScript = GetComponentInChildren<PlayerCharacter>();


            if (gameObject.tag == "Player")
            {
                if (playerScript)
                    playerScript.isMoveFlag = true;

                GaugeManager.Instance.UseHpGauge(1);

                if (Hp <= 0) Die(isPlayer: true);
            }
            else
            {
                if (Hp <= 0) Die();
            }
        }
    }


    // ==========================================
    // InvincibleCoroutine(): 無敵時間処理
    // ==========================================
    public IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleDuration);
        isInvincible = false;
    }


    // ==========================================
    // KnockbackRoutine(Vector3 direction): ノックバック処理
    // 流れ:
    // 1. ノックバックフラグ有効化
    // 2. Lerp により指定距離 & 指定時間移動
    // 3. 終了後: 空中状態へ移行 + 縦速度リセット
    // 4. ノックバック解除
    // ==========================================
    protected IEnumerator KnockbackRoutine(Vector3 direction)
    {
        isKnockback = true;

        float knockbackTotalDistance = 2.0f;
        float knockbackDuration = 0.2f;
        float elapsedTime = 0f;

        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + direction.normalized * knockbackTotalDistance;
        endPos.y += 1f;

        while (elapsedTime < knockbackDuration)
        {
            float t = elapsedTime / knockbackDuration;
            transform.position = Vector3.Lerp(startPos, endPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;

        hasAir = true;
        IsGrounded = false;
        verticalVelocity = 0f;

        isKnockback = false;
    }


    // ==========================================
    // Die(bool isPlayer=false): キャラクター消滅処理
    // 流れ:
    // 1. Player の場合: GameOver フラグを通知
    // 2. 消滅エフェクト再生
    // 3. Destroy(gameObject) で削除
    // ==========================================
    protected virtual void Die(bool isPlayer = false)
    {
        if (isPlayer)
        {
            SceneLoadManager.Instance?.SetGameOverFlag(true);
        }

        PlayEffect(slashEffectPrefab);
        Destroy(gameObject);
    }


    // ==========================================
    // HitAnimation(): 被弾アニメーション（派生クラスで実装）
    // ==========================================
    protected virtual void HitAnimation() { }


    // ==========================================
    // PlayEffect(GameObject EffectObj): エフェクト再生
    // 流れ:
    // 1. Prefab を Instantiate
    // 2. 一定時間後に Destroy
    // ==========================================
    private void PlayEffect(GameObject EffectObj)
    {
        if (EffectObj == null) return;

        GameObject effect = Instantiate(EffectObj, transform.position, transform.rotation);
        Destroy(effect, 0.15f);
    }
}

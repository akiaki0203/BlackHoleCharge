using UnityEngine;
using System.Collections.Generic;

// ==========================================
// BlackHole: ブラックホール攻撃クラス
// 機能:
// - 攻撃オブジェクトや敵を吸引し中心へ集める
// - 吸引範囲の拡大アニメーション
// - 寿命管理（一定時間後に消滅）
// - 中心到達したオブジェクトは破壊しゲージ加算
// - CollisionManager 経由で対象管理
// ==========================================
public class BlackHole : SuctionObjectBase
{
    [Header("吸引パラメータ")]
    public float suctionRange = 5f;                      // 現在の吸引範囲（動的に拡大）
    [SerializeField] private float suctionRangeRatio = 3f; // 吸引範囲の拡大速度
    [SerializeField] private float suctionScaleRatio = 1f; // 見た目スケール拡大速度
    [SerializeField] private float suctionSpeed = 2f;      // 吸引速度
    public float destroyRange = 0.5f;                      // 中心到達判定距離

    [Header("寿命")]
    [SerializeField] private float lifeTime = 3f;          // 生存時間
    [SerializeField] private float elapsedTime = 0f;       // 経過時間

    // 吸引対象管理
    private readonly HashSet<SuctionEnergyObject> targetsInRange = new();
    private readonly HashSet<EnemyCharacter> enemysInRange = new();


    // ==========================================
    // GetRadius(): CollisionManager が参照する現在の吸引半径
    // ==========================================
    public override float GetRadius() => suctionRange;


    // ==========================================
    // OnDestroy(): 破壊時処理
    // 流れ:
    // 1. 対象に「吸引解除」を通知
    // 2. 管理リストをクリア
    // 3. CollisionManager から登録解除
    // ==========================================
    void OnDestroy()
    {
        if (!Application.isPlaying) return;

        foreach (var target in targetsInRange)
        {
            if (target != null)
                target.isAbsorbed = false;
        }

        targetsInRange.Clear();
        enemysInRange.Clear();

        CollisionManager.Instance?.UnregisterSuctionObject(this);
    }


    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. ブラックホールの範囲・スケール拡大
    // 2. 寿命超過 → 吸引対象がいなければ消滅
    // 3. 攻撃オブジェクトの吸引
    // 4. 敵キャラクターの吸引
    // ==========================================
    void Update()
    {
        // --- 1. 範囲・スケール拡大 ---
        suctionRange += suctionRangeRatio * Time.deltaTime;
        transform.localScale += Vector3.one * suctionScaleRatio * Time.deltaTime;

        // --- 2. 寿命判定 ---
        elapsedTime += Time.deltaTime;
        if (elapsedTime >= lifeTime && targetsInRange.Count == 0)
        {
            Destroy(gameObject);
            return;
        }

        // --- 3. 攻撃オブジェクト吸引 ---
        AbsorbEnergyObjects();

        // --- 4. 敵キャラクター吸引 ---
        AbsorbEnemies();
    }


    // ==========================================
    // AbsorbEnergyObjects(): 吸引オブジェクト処理
    // 流れ:
    // - 吸引 & 周回移動
    // - 中心到達で破棄 & ゲージ加算
    // ==========================================
    private void AbsorbEnergyObjects()
    {
        var removeList = new List<SuctionEnergyObject>();

        foreach (var target in targetsInRange)
        {
            if (target == null)
            {
                removeList.Add(target);
                continue;
            }

            target.isAbsorbed = true;

            Vector3 offset = target.transform.position - transform.position;
            float distance = offset.magnitude;

            // 中心に到達 → 破壊
            if (distance < destroyRange)
            {
                removeList.Add(target);
                CollisionManager.Instance.UnregisterSuctionObject(target);
                Destroy(target.gameObject);

                GaugeManager.Instance.AddPowerGauge(5);
                continue;
            }

            // 吸引処理
            ApplySuctionMovement(target.transform, offset);
        }

        // 後処理
        foreach (var t in removeList)
            targetsInRange.Remove(t);
    }


    // ==========================================
    // AbsorbEnemies(): 敵吸引処理
    // ==========================================
    private void AbsorbEnemies()
    {
        var removeList = new List<EnemyCharacter>();

        foreach (var enemy in enemysInRange)
        {
            if (enemy == null)
            {
                removeList.Add(enemy);
                continue;
            }

            Vector3 offset = enemy.transform.position - transform.position;

            // ※ 現在は位置更新は適用していない（演出のみ）
            ApplySuctionMovement(enemy.transform, offset, applyPosition: false);
        }

        foreach (var e in removeList)
            enemysInRange.Remove(e);
    }


    // ==========================================
    // ApplySuctionMovement():
    // 吸引オブジェクト共通移動処理
    // 流れ:
    // 1. 中心の周囲を円運動させる
    // 2. 内向きベクトルで中心へ寄せる
    // 3. applyPosition = true の場合のみ transform 更新
    // ==========================================
    private void ApplySuctionMovement(Transform target, Vector3 offset, bool applyPosition = true)
    {
        float angleSpeed = 180f;

        Quaternion rotation = Quaternion.AngleAxis(angleSpeed * Time.deltaTime, Vector3.up);
        Vector3 rotatedOffset = rotation * offset;

        Vector3 inward = -rotatedOffset.normalized * suctionSpeed * Time.deltaTime;
        Vector3 newPos = transform.position + rotatedOffset + inward;

        if (applyPosition)
            target.position = newPos;
    }


    // ==========================================
    // SetTargetInRange(): 吸引対象登録/解除（攻撃オブジェクト）
    // ==========================================
    public void SetTargetInRange(SuctionEnergyObject target, bool inRange)
    {
        if (target == null) return;

        if (inRange)
            targetsInRange.Add(target);
        else
            targetsInRange.Remove(target);
    }

    // ==========================================
    // SetEnemyInRange(): 吸引対象登録/解除（敵）
    // ==========================================
    public void SetEnemyInRange(EnemyCharacter target, bool inRange)
    {
        if (target == null) return;

        if (inRange)
            enemysInRange.Add(target);
        else
            enemysInRange.Remove(target);
    }
}

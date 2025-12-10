using UnityEngine;

// ==========================================
// 投擲剣攻撃クラス
// 機能:
// - プレイヤーから投げられる剣
// - 一定時間で自動消滅
// - 横倒し状態での Box 当たり判定を提供
// ==========================================
public class RotatingSword : AttackObjectBase
{
    private float attackTimer = 0f;      // 存在時間タイマー
    private const float lifeTime = 1f;   // 自動消滅時間（秒）


    // ==========================================
    // Start(): 初期設定
    // 流れ:
    // 1. 剣を横倒しに固定（見た目の向き調整）
    // ==========================================
    void Start()
    {
        transform.rotation = Quaternion.Euler(90f, 0f, 90f);
    }


    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. attackTimer を加算
    // 2. 一定時間経過で Destroy
    // ==========================================
    void Update()
    {
        attackTimer += Time.deltaTime;

        if (attackTimer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }


    // ==========================================
    // GetSize(): Box 当たり判定サイズ取得
    // 流れ:
    // - 横長の剣を想定
    // - X:長さ, Y:厚み, Z:幅
    // ==========================================
    public override Vector3 GetSize()
    {
        return new Vector3(3f, 0.5f, 1f);
    }
}

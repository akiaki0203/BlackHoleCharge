using UnityEngine;

// ==========================================
// エネルギーオブジェクトクラス
// 機能:
// - ブラックホールに吸収されるオブジェクト
// - 寿命で自動消滅
// - 回転アニメーション
// ==========================================
public class SuctionEnergyObject : SuctionObjectBase
{
    [Header("判定関連")]
    public float collisionRadius = 0.5f;        // 当たり判定半径

    [Header("寿命管理")]
    [SerializeField] private float destroyTime = 0f; // 自動消滅までの時間
    private float elapsedTime = 0f;                 // 経過時間

    public bool isAbsorbed = false;  // ブラックホールに吸収されたかどうか

    private bool prevAbsorbed = false; // 状態変化チェック用


    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. 吸収されていなければ寿命カウント
    // 2. 寿命到達で Destroy
    // 3. 演出として Y 軸回転
    // 4. 吸収状態変化時にカウンターリセット
    // ==========================================
    void Update()
    {
        // 吸収状態が変わったタイミングで寿命リセット
        if (isAbsorbed != prevAbsorbed)
        {
            elapsedTime = 0f;
            prevAbsorbed = isAbsorbed;
        }

        if (!isAbsorbed)
        {
            // 寿命カウント
            elapsedTime += Time.deltaTime;

            if (elapsedTime >= destroyTime)
            {
                Destroy(gameObject);
                return;
            }

            // 見た目用回転
            transform.Rotate(0f, 120f * Time.deltaTime, 0f);
        }
    }

    // ==========================================
    // OnDestroy(): 破棄時処理
    // 流れ:
    // 1. CollisionManager から登録解除
    // ==========================================
    void OnDestroy()
    {
        CollisionManager.Instance?.UnregisterSuctionObject(this);
    }

    // ==========================================
    // GetRadius(): 当たり判定用半径取得（オーバーライド）
    // ==========================================
    public override float GetRadius() => collisionRadius;
}

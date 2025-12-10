using UnityEngine;


// ==========================================
// AttackController: 攻撃生成管理クラス
// 機能:
// - ブラックホール、エナジーボール、投擲剣の生成
// - プレイヤーの位置と向きに応じた攻撃発生
// - 攻撃サイズ・速度などのパラメータ設定
// ==========================================
public class AttackController : MonoBehaviour
{
    [Header("攻撃プレハブ")]
    [SerializeField] private GameObject blackHolePrefab;      // ブラックホール
    [SerializeField] private GameObject energyBallPrefab;     // エナジーボール
    [SerializeField] private GameObject projectilePrefab;     // 投擲剣（プロジェクタイル）

    [Header("攻撃パラメータ")]
    [SerializeField] private float energyBallSpeed = 10f;     // エナジーボール初速


    // ==========================================
    // SpawnBlackHole(float spawnPoint, float groundOffset)
    // ブラックホール生成
    // 流れ:
    // 1. プレイヤー正面・指定距離の位置に生成
    // 2. 地面高さ + オフセットぶんY座標を補正
    // 3. BlackHole コンポーネント取得（今後の設定に備える）
    // ==========================================
    public void SpawnBlackHole(float spawnPoint, float groundOffset)
    {
        Vector3 spawnPos =
            transform.position
            + transform.forward.normalized * spawnPoint
            + new Vector3(0, groundOffset + 2, 0);

        GameObject bhObj = Instantiate(blackHolePrefab, spawnPos, Quaternion.identity);

        BlackHole currentBlackHole = bhObj.GetComponent<BlackHole>();
        // ※ 必要ならここでパラメータ設定可能
    }


    // ==========================================
    // SpawnEnergyBall(float chargeRatio, float groundOffset)
    // エナジーボール生成
    // 流れ:
    // 1. プレイヤー正面に生成（高さを補正）
    // 2. 本体のスケールをチャージ率で拡大
    // 3. 子オブジェクトも同様にスケーリング
    // 4. 攻撃力を加算し、前方へ初速を与える
    // ==========================================
    public void SpawnEnergyBall(float chargeRatio, float groundOffset)
    {
        Vector3 spawnPos =
            transform.position
            + transform.forward
            + new Vector3(0, groundOffset, 0);

        GameObject energyballObj =
            Instantiate(energyBallPrefab, spawnPos, Quaternion.identity);

        AttackEnergyBall energy = energyballObj.GetComponent<AttackEnergyBall>();

        // 大きさをチャージ量に応じて拡大
        Vector3 newScale = new Vector3(
            transform.localScale.x + chargeRatio * 1.3f,
            transform.localScale.y + chargeRatio * 1.3f,
            transform.localScale.z + chargeRatio * 1.3f
        );

        energy.transform.localScale = newScale;

        // 子オブジェクトも一緒に拡大
        foreach (Transform child in energy.transform)
        {
            child.localScale = newScale;
        }

        // 攻撃力増加
        energy.Attackplus(chargeRatio);

        // 前方へ初速を与える
        energy.SetInitialVelocity(transform.forward * energyBallSpeed * 1.2f);
    }


    // ==========================================
    // SpawnProjectile()
    // 投擲剣生成
    // 流れ:
    // 1. プレイヤー右手方向に投擲剣を生成
    // 2. プレイヤーの子オブジェクトとしてアタッチ
    // 3. ローカル座標を調整して手元から前方へ配置
    // ==========================================
    public void SpawnProjectile()
    {
        GameObject swordObj = Instantiate(
            projectilePrefab,
            transform.position + -transform.right,  // 右手側
            transform.rotation
        );

        // プレイヤーの子にする
        swordObj.transform.SetParent(transform);

        // 手元っぽい位置に調整
        swordObj.transform.localPosition = new Vector3(-0.5f, 0f, 0.5f);
    }
}

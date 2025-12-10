using System.Collections;
using UnityEngine;

// ==========================================
// 攻撃オブジェクト基底クラス
// 機能:
// - 攻撃の当たり判定管理（Sphere / Box）
// - 攻撃力（BaseDamage）の保持
// - 生成時エフェクト再生
// - CollisionManager への登録・解除
// ==========================================

// ==========================================
// HitShape: 当たり判定の形状タイプ
// Sphere: 球型
// Box:    ボックス型
// ==========================================
public enum HitShape
{
    Sphere,
    Box
}

public class AttackObjectBase : MonoBehaviour
{
    [SerializeField] private GameObject SpawnEffectPrefab; // 攻撃生成時エフェクト

    [Header("攻撃力")]
    public float BaseDamage; // 基本攻撃力

    [Header("当たり判定")]
    public HitShape hitShape = HitShape.Box; // 当たり判定形状
    [SerializeField] private bool useWorldTransform = true; // true=ワールドスケール参照、false=ローカルスケール参照

    // ==========================================
    // Awake(): 初期化処理
    // 流れ:
    // 1. 攻撃オブジェクト生成時のエフェクト再生
    // ==========================================
    public void Awake()
    {
        AttackObjEffect(SpawnEffectPrefab);
    }

    // ==========================================
    // GetPosition(): 攻撃オブジェクトの現在座標を取得
    // ==========================================
    public virtual Vector3 GetPosition()
    {
        return transform.position;
    }

    // ==========================================
    // GetSize(): 当たり判定用のスケール取得
    // 流れ:
    // - useWorldTransform=true : transform.lossyScale（ワールドの実スケール）
    // - useWorldTransform=false: transform.localScale（ローカルスケール）
    // ==========================================
    public virtual Vector3 GetSize()
    {
        return useWorldTransform ? transform.lossyScale : transform.localScale;
    }

    // ==========================================
    // GetRotation(): 回転値の取得
    // 流れ:
    // - useWorldTransform=true : 実際の回転を返す
    // - useWorldTransform=false: 回転を無視して identity を返す
    // ==========================================
    public virtual Quaternion GetRotation()
    {
        return useWorldTransform ? transform.rotation : Quaternion.identity;
    }

    // ==========================================
    // GetRadius(): Sphere 用の半径取得
    // ※ 派生クラスで上書きする想定
    // ==========================================
    public virtual float GetRadius()
    {
        return 1f;
    }

    // ==========================================
    // Owner: この攻撃の所有者（プレイヤー・敵など）
    // ==========================================
    public CharacterBase Owner { get; set; }

    // ==========================================
    // OnHit(CharacterBase target): 当たり判定ヒット時の処理
    // ※ 子クラスで override してダメージ処理など実装
    // ==========================================
    public virtual void OnHit(CharacterBase target)
    {
        Debug.Log($"{name} hit {target.name}");
    }

    // ==========================================
    // OnEnable(): 有効化時処理
    // 流れ:
    // 1. CollisionManager の生成待ち
    // 2. RegisterAttackobject() で登録
    // ==========================================
    private void OnEnable()
    {
        StartCoroutine(WaitAndRegister());
    }

    // ==========================================
    // WaitAndRegister(): CollisionManager 登録遅延処理
    // 流れ:
    // - CollisionManager.Instance が null の間待機
    // - 生成後に RegisterAttackobject() 実行
    // ==========================================
    private IEnumerator WaitAndRegister()
    {
        while (CollisionManager.Instance == null)
            yield return null;

        CollisionManager.Instance.RegisterAttackobject(this);
    }

    // ==========================================
    // OnDisable(): 無効化された際の登録解除処理
    // ==========================================
    public void OnDisable()
    {
        CollisionManager.Instance?.UnregisterAttackobject(this);
    }

    // ==========================================
    // AttackObjEffect(GameObject EffectObj)
    // 攻撃生成時のエフェクト再生
    // 流れ:
    // 1. Prefab を現在位置に Instantiate
    // 2. 0.2秒後に自動破棄
    // ==========================================
    public void AttackObjEffect(GameObject EffectObj)
    {
        if (EffectObj == null) return;

        GameObject effect = Instantiate(EffectObj, transform.position, transform.rotation);
        Destroy(effect, 0.2f);
    }
}

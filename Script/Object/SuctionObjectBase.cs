using UnityEngine;

// ==========================================
// 吸引オブジェクト基底クラス
// 機能:
// - ブラックホールなど吸引系オブジェクトの共通処理
// - CollisionManager への自動登録
// - 位置・吸引半径の取得用インターフェース提供
// ==========================================
public class SuctionObjectBase : MonoBehaviour
{
    // 基底クラスのデフォルト半径（継承先で上書き可能）
    protected const float DEFAULT_RADIUS = 0.5f;

    // ==========================================
    // Start(): 初期処理
    // 流れ:
    // 1. CollisionManager に自身を登録
    // ==========================================
    protected virtual void Start()
    {
        CollisionManager.Instance.RegisterSuctionObject(this);
    }

    // ==========================================
    // GetPosition(): 現在座標を取得
    // ==========================================
    public virtual Vector3 GetPosition()
    {
        return transform.position;
    }

    // ==========================================
    // GetRadius(): 吸引範囲（判定用半径）を取得
    // 流れ:
    // - 基底では DEFAULT_RADIUS を返す
    // - 継承先で必要に応じてオーバーライド可能
    // ==========================================
    public virtual float GetRadius()
    {
        return DEFAULT_RADIUS;
    }
}

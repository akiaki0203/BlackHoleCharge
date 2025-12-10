using UnityEngine;

// ==========================================
// 地面管理クラス（GroundController）
// 機能:
// - キャラクター接地判定に必要な地面データを提供
// - 地面の中心座標・サイズ・法線・高さの取得
// - CollisionManager に自身を登録してアクセス可能にする
// ==========================================
public class GroundController : MonoBehaviour
{
    [Header("地面のボックスサイズ")]
    public Vector3 GroundCubesize;     // 地面コリジョンのサイズ（X, Y, Z）

    // ==========================================
    // Start(): 初期化処理
    // 流れ:
    // 1. CollisionManager のインスタンスが存在すれば
    //    ground プロパティにこの GroundController を登録する
    // ==========================================
    void Start()
    {
        if (CollisionManager.Instance != null)
        {
            CollisionManager.Instance.ground = this;
        }
    }

    // ==========================================
    // GetPosition()
    // 機能:
    // - 地面オブジェクトの中心座標を返す
    // ==========================================
    public Vector3 GetPosition()
    {
        return transform.position;
    }

    // ==========================================
    // GetSize()
    // 機能:
    // - 地面ボックスのサイズを返す
    //   ※ CharacterController などの接地処理で使用
    // ==========================================
    public Vector3 GetSize()
    {
        return GroundCubesize;
    }

    // ==========================================
    // GetGroundNormal(Vector3 position)
    // 機能:
    // - 指定座標付近の地面法線を返す
    // 流れ:
    // 1. 現状は「ボックス平面＝transform.up」を返す簡易版
    // 備考:
    // - 傾斜地形を導入したい場合は、ここで法線の計算を行う
    // ==========================================
    public Vector3 GetGroundNormal(Vector3 position)
    {
        return transform.up;
    }

    // ==========================================
    // GetGroundHeight(Vector3 position)
    // 機能:
    // - 指定座標（XZ）における地面の高さ（Y）を返す
    // 流れ:
    // 1. 現在は地面中心の Y 座標を返す簡易実装
    // 備考:
    // - 傾斜のある地面にする場合、XZに応じた補正計算を追加する
    // ==========================================
    public float GetGroundHeight(Vector3 position)
    {
        return transform.position.y;
    }
}

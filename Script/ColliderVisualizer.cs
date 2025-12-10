using UnityEngine;

// ==========================================
// デバッグ用当たり判定可視化クラス
// 機能:
// - Sceneビューにワイヤーフレームでコライダー範囲を描画
// - Cube または Sphere の形状に対応
// - 当たり判定の確認・調整用
// ==========================================
public class ColliderVisualizer : MonoBehaviour
{
    [Header("Collision Settings")]
    public Vector3 sizeA = Vector3.one;   // Cube 判定サイズ
    public float radiusA = 0f;            // Sphere 判定半径

    [Header("Display Flags")]
    public bool CubeFlag = false;         // Cube 表示フラグ
    public bool SphereFlag = false;       // Sphere 表示フラグ


    // ==========================================
    // OnDrawGizmos(): Sceneビューに当たり判定を描画
    // 流れ:
    // 1. Gizmos の色を緑に設定
    // 2. CubeFlag が true → ワイヤーフレームCube描画
    // 3. SphereFlag が true → ワイヤーフレームSphere描画
    // ==========================================
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        // Cube判定の可視化
        if (CubeFlag)
        {
            Gizmos.DrawWireCube(transform.position, sizeA);
        }

        // Sphere判定の可視化
        if (SphereFlag)
        {
            Gizmos.DrawWireSphere(transform.position, radiusA);
        }
    }
}

using UnityEngine;

// ==========================================
// 当たり判定ヘルパークラス（静的クラス）
// 機能:
// - AABB 同士の判定
// - Sphere 同士の判定
// - Sphere と Box (AABB/OBB) の判定
// - 2点間の距離判定（高速版）
// ==========================================
public static class HitController
{
    // ==========================================
    // CheckAABBCollision():
    // 軸揃え直方体同士の衝突判定（AABB vs AABB）
    // 流れ:
    // 1. 各軸（X,Y,Z）で中心距離を計算
    // 2. 「距離 < サイズ合計の半分」なら衝突とみなす
    // ==========================================
    public static bool CheckAABBCollision(Vector3 posA, Vector3 sizeA, Vector3 posB, Vector3 sizeB)
    {
        return Mathf.Abs(posA.x - posB.x) < (sizeA.x + sizeB.x) * 0.5f &&
               Mathf.Abs(posA.y - posB.y) < (sizeA.y + sizeB.y) * 0.5f &&
               Mathf.Abs(posA.z - posB.z) < (sizeA.z + sizeB.z) * 0.5f;
    }


    // ==========================================
    // CheckCircleCollision():
    // 球体同士の衝突判定（Sphere vs Sphere）
    // 流れ:
    // 1. 中心間距離の2乗を計算（距離計算より高速）
    // 2. 半径の合計の2乗と比較して衝突を判定
    // ==========================================
    public static bool CheckCircleCollision(Vector3 posA, float radiusA, Vector3 posB, float radiusB)
    {
        float distSqr = (posA - posB).sqrMagnitude;
        float radiusSum = radiusA + radiusB;

        return distSqr < radiusSum * radiusSum;
    }


    // ==========================================
    // CheckSphereBoxCollision():
    // 球と軸揃えボックス（AABB）の衝突判定
    // 流れ:
    // 1. AABB の各面に対して「球の中心に最も近い点」を求める
    // 2. その点と球中心の距離の2乗 < 半径の2乗 なら衝突
    // ==========================================
    public static bool CheckSphereBoxCollision(Vector3 sphereCenter, float sphereRadius, Vector3 boxCenter, Vector3 boxSize)
    {
        Vector3 halfSize = boxSize * 0.5f;

        // 最近接点を求める
        Vector3 closestPoint = new Vector3(
            Mathf.Max(boxCenter.x - halfSize.x, Mathf.Min(sphereCenter.x, boxCenter.x + halfSize.x)),
            Mathf.Max(boxCenter.y - halfSize.y, Mathf.Min(sphereCenter.y, boxCenter.y + halfSize.y)),
            Mathf.Max(boxCenter.z - halfSize.z, Mathf.Min(sphereCenter.z, boxCenter.z + halfSize.z))
        );

        float distanceSq = (closestPoint - sphereCenter).sqrMagnitude;
        return distanceSq < sphereRadius * sphereRadius;
    }


    // ==========================================
    // CheckOBBSphereCollision():
    // 球と回転付きボックス（OBB）の衝突判定
    // 流れ:
    // 1. 球の中心を OBB のローカル空間へ変換
    // 2. ローカル空間で AABB として最近接点を求める
    // 3. 球の中心と最近接点の距離で衝突を判定
    // ==========================================
    public static bool CheckOBBSphereCollision(
        Vector3 sphereCenter, float sphereRadius,
        Vector3 boxCenter, Vector3 boxSize, Quaternion boxRotation)
    {
        // 1. 球の中心 → OBB のローカル空間
        Vector3 localSphereCenter = Quaternion.Inverse(boxRotation) * (sphereCenter - boxCenter);

        Vector3 halfSize = boxSize * 0.5f;

        // 2. AABB の最近接点
        Vector3 closestPoint = Vector3.Max(-halfSize, Vector3.Min(localSphereCenter, halfSize));

        // 3. 衝突判定
        float sqrDistance = (localSphereCenter - closestPoint).sqrMagnitude;
        return sqrDistance <= sphereRadius * sphereRadius;
    }


    // ==========================================
    // IsWithinDistance():
    // 2点が指定距離以内か判定（平方距離使用の高速版）
    // 流れ:
    // 1. (a - b)^2 を計算
    // 2. 「distance^2 より小さい」なら距離内
    // ==========================================
    public static bool IsWithinDistance(Vector3 a, Vector3 b, float distance)
    {
        return (a - b).sqrMagnitude < distance * distance;
    }
}

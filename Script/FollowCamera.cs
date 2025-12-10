using UnityEngine;

// ==========================================
// プレイヤー追従カメラクラス
// 機能:
// - プレイヤーの背後から追従
// - プレイヤー周囲を左右回転して見た目を調整
// - 距離・高さを一定に保ちながらスムーズに追従
// - 注視点オフセットにより視線位置を調整
// ==========================================
public class FollowCamera : MonoBehaviour
{
    [Header("追従対象")]
    public Transform target;           // プレイヤー（追従対象）
    public float followSpeed = 5f;     // カメラ追従の滑らかさ

    [Header("カメラ位置設定")]
    public float distance = 7f;        // 水平方向の距離
    public float height = 6f;          // 上方向の高さ

    [Header("注視点オフセット設定")]
    public Vector3 lookOffset = new Vector3(0f, 1.5f, 0f); // プレイヤーのどこを見るか

    private float currentAngle = 0f;   // カメラの水平回転角度


    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. target が存在するかチェック
    // 2. プレイヤー周囲の回転入力を取得
    // 3. 入力に応じて水平回転角度 (currentAngle) 更新
    // 4. 回転角度からカメラ位置オフセットを計算
    // 5. Lerp によるスムーズな追従
    // 6. プレイヤー（+オフセット）を LookAt で注視
    // ==========================================
    void Update()
    {
        if (target == null) return;

        // -----------------------------
        // 2. 回転入力取得 (矢印キー + 右スティック)
        // -----------------------------
        float rotateInput = 0f;

        if (Input.GetKey(KeyCode.RightArrow))
            rotateInput -= 1f;

        if (Input.GetKey(KeyCode.LeftArrow))
            rotateInput += 1f;

        rotateInput += Input.GetAxis("RightStickHorizontal");

        // -----------------------------
        // 3. 回転角度更新
        // -----------------------------
        float rotationSpeed = 60f;

        if (Mathf.Abs(rotateInput) > 0.1f)
        {
            currentAngle += rotateInput * rotationSpeed * Time.deltaTime;
        }

        // -----------------------------
        // 4. 回転角度から位置オフセット計算
        // -----------------------------
        float rad = Mathf.Deg2Rad * currentAngle;
        Vector3 offset = new Vector3(Mathf.Sin(rad), 0f, -Mathf.Cos(rad)) * distance;
        offset.y = height;

        Vector3 desiredPosition = target.position + offset;

        // -----------------------------
        // 5. 滑らかに追従
        // -----------------------------
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        // -----------------------------
        // 6. 注視点に向ける
        // -----------------------------
        Vector3 lookTarget = target.position + lookOffset;
        transform.LookAt(lookTarget);
    }
}

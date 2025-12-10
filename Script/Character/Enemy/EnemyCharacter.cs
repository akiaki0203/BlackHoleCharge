using UnityEngine;
using System.Collections;

// ==========================================
// EnemyCharacter: 敵キャラクター基底クラス
// 機能:
// - プレイヤー追尾（円運動 + 距離維持）
// - 被ダメージ・ノックバック・接地管理
// - ジャンプ / 攻撃生成は派生クラスが実装
// - 消滅時にエネルギー(energySpawnPrefab) を生成
// ==========================================
public class EnemyCharacter : CharacterBase
{
    // ==========================================
    // エネルギー生成設定
    // ==========================================
    [Header("エネルギー関連")]
    [SerializeField] private GameObject energySpawnPrefab;  // 消滅時に生成するエネルギー

    // ==========================================
    // 敵状態管理
    // Moving: 通常行動（移動・追尾）
    // Hit:     被ダメージ中（ノックバック・硬直）
    // ==========================================
    [Header("エネミー状態管理")]
    [SerializeField] protected EnemyState currentState = EnemyState.Moving;
    protected enum EnemyState { Moving, Hit }

    // ==========================================
    // 内部参照
    // ==========================================
    [Header("内部参照")]
    protected Animator anim;
    protected Transform playerTransform;

    // ==========================================
    // 追尾挙動設定
    // 追尾速度、円運動パラメータ、視野判定、追尾方向のキャッシュなど
    // ==========================================
    [Header("追尾挙動")]
    [SerializeField] private float followSpeed = 3f;     // プレイヤー方向への移動速度
    public float orbitRadius = 2f;                       // 円運動半径
    public float orbitAngularSpeed = 90f;                // 角速度（度/秒）
    private float currentAngle = 0f;

    private float followTime = 0f;
    [SerializeField] private float follIowInterval = 1f; // 追尾方向の更新間隔
    private Vector3 cachedDirection;

    [SerializeField] private bool isTargetVisible = true;  // プレイヤーが視野内か
    [SerializeField] public bool suctionFlag = false;      //（付随処理用フラグ？）

    // ==========================================
    // Start(): 初期化処理
    // 流れ:
    // 1. Animator を取得
    // 2. プレイヤーを Tag から検索し Transform を保持
    // ==========================================
    protected virtual void Start()
    {
        anim = GetComponent<Animator>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    // ==========================================
    // MoveEnemy(): プレイヤーを中心に円運動しつつ追尾移動
    // 流れ:
    // 1. プレイヤー位置を取得
    // 2. 現在の角度を進めて円周上ターゲット位置を算出
    // 3. 空中 or 接地状態で Y を補正
    // 4. 移動方向を作成して速度反映
    // 5. アニメーション更新
    // ==========================================
    protected void MoveEnemy()
    {
        if (!isTargetVisible) return;
        if (playerTransform == null) return;

        Vector3 playerPos = playerTransform.position;

        // 円運動角度更新
        currentAngle += orbitAngularSpeed * Time.deltaTime;
        if (currentAngle > 360f) currentAngle -= 360f;

        // 円周上のターゲット位置（XZ）
        Vector3 orbitTargetPos = playerPos + new Vector3(
            Mathf.Cos(currentAngle * Mathf.Deg2Rad) * orbitRadius,
            0f,
            Mathf.Sin(currentAngle * Mathf.Deg2Rad) * orbitRadius
        );

        // 地上/空中に応じて Y 高さ補正
        orbitTargetPos.y = hasAir ? playerPos.y : transform.position.y;

        // 方向ベクトル作成
        Vector3 moveDir = (orbitTargetPos - transform.position).normalized;

        // 移動実行
        transform.position += moveDir * followSpeed * Time.deltaTime;

        // アニメーション（移動）
        anim.SetInteger("Action", 1);
    }

    // ==========================================
    // Die(): 敵消滅処理
    // 流れ:
    // 1. ゲーム中（クリア/オーバー/タイトル以外）ならエネルギー生成
    // 2. CharacterBase の Die() を呼んで消滅手続き
    // ==========================================
    protected override void Die(bool isPlayer = false)
    {
        string scene = SceneLoadManager.Instance.GetCurrentSceneName();

        // 指定シーン以外でのみエネルギーをドロップ
        if (scene != "GameClearScene" &&
            scene != "GameOverScene" &&
            scene != "TitleScene")
        {
            SpawnSafeObject();
        }

        base.Die();
    }

    // ==========================================
    // FaceTarget(): プレイヤー方向を向く
    // 流れ:
    // 1. 追尾方向（XZ）を取得/キャッシュ
    // 2. 前方ベクトルとの角度から回転速度を計算
    // 3. Slerp により回転適用
    // 4. 視野内フラグ isTargetVisible を更新
    // ==========================================
    protected void FaceTarget(
        float viewAngle = 80f,
        float maxRotateSpeed = 1.5f,
        float minRotateSpeed = 1f)
    {
        if (playerTransform == null) return;

        // 追尾方向の更新間隔処理
        followTime += Time.deltaTime;
        if (followTime > follIowInterval || !isTargetVisible)
        {
            cachedDirection = playerTransform.position - transform.position;
            cachedDirection.y = 0f;
            followTime = 0f;
        }

        if (cachedDirection.sqrMagnitude < 0.01f) return;

        // 前方方向との角度差を確認
        float angle = Vector3.Angle(transform.forward, cachedDirection);

        // 角度によって最大～最小回転速度を補間
        float t = Mathf.InverseLerp(viewAngle / 2f, 180f, angle);
        float rotateSpeed = Mathf.Lerp(maxRotateSpeed, minRotateSpeed, t);

        // 回転
        Quaternion targetRot = Quaternion.LookRotation(cachedDirection);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotateSpeed * Time.deltaTime
        );

        // 視野内判定
        isTargetVisible = (angle <= viewAngle * 0.5f);
    }

    // ==========================================
    // SpawnSafeObject(): エネルギー生成
    // ==========================================
    public void SpawnSafeObject()
    {
        Instantiate(energySpawnPrefab, transform.position, Quaternion.identity);
    }

    // ==========================================
    // HitAnimation(): 被ダメージ時処理
    // 流れ:
    // 1. 状態を Hit に変更
    // 2. Hit アニメーション再生
    // 3. 0.3秒後に Moving へ復帰
    // ==========================================
    protected override void HitAnimation()
    {
        currentState = EnemyState.Hit;
        anim.SetInteger("Action", 2);
        StartCoroutine(ResetFromHit());
    }

    private IEnumerator ResetFromHit()
    {
        yield return new WaitForSeconds(0.3f);
        currentState = EnemyState.Moving;
        anim.SetInteger("Action", 1);
    }
}

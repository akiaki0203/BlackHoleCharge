using System.Collections;
using System.Linq;
using UnityEngine;

// ==========================================
// PlayerCharacter: プレイヤーキャラクタークラス
// ------------------------------------------
// 機能:
// - 移動処理（カメラ方向依存）
// - ジャンプ（長押しチャージ式）
// - エネルギーボール攻撃（X長押し）
// - スピン攻撃（攻撃モード＝Spin）
// - ブラックホール生成（Z長押し → 距離ポインタ）
// - 攻撃モード切替 (Energy / Spin)
// - UI更新 / カメラ連動
// - 状態管理（Moving / Hit / Attacking）
// ==========================================
public class PlayerCharacter : CharacterBase
{
    // ==========================================
    // ブラックホール ポインタ関連
    // - Z長押しすると、前方距離が「波のように増減」
    // - ポインタをその地点に表示して距離を可視化
    // ==========================================
    [Header("ブラックホール ポインタ")]
    [SerializeField] private GameObject blackHolePointerPrefab;

    private GameObject blackHolePointerObj;       // 実体オブジェクト
    private Transform blackHolePointerTransform;  // Transformキャッシュ

    // ==========================================
    // 攻撃関連（EnergyBall / SpinAttack）
    // ==========================================
    [Header("アタック")]
    private bool isSpinAttackActive = false; // スピン攻撃が有効か
    [SerializeField] private float rotateSpeed = 540f; // スピン回転速度
    [SerializeField] private float spinDuration = 1.2f; // スピン継続時間
    private float spinTimer = 0f; // スピン時間計測用

    private bool isAirAttackActive = false; // 空中攻撃中フラグ

    // ==========================================
    // プレイヤー状態管理
    // - Moving   : 通常行動
    // - Hit      : 被弾硬直
    // - Attacking: 攻撃モーション中
    // ==========================================
    [Header("プレイヤー状態管理")]
    private PlayerState currentState = PlayerState.Moving;

    private enum PlayerState
    {
        Moving,
        Hit,
        Attacking
    }

    // ==========================================
    // UI / カメラ
    // - attackUis: 選択中の攻撃UIを変更するために使用
    // - followCamera: カメラ基準で移動方向を決定
    // ==========================================
    [Header("UI / カメラ")]
    protected AttackUi[] attackUis;
    public FollowCamera followCamera;

    // ==========================================
    // チャージ攻撃（X長押し）
    // - chargeTime: 長押し時間
    // - maxEnergyChargeTime: 最大チャージ時間
    // - chargeMultiplier: ゲージ消費速度
    // ==========================================
    [Header("チャージ攻撃")]
    private bool isCharging = false;
    private float chargeTime = 0f;
    public float maxEnergyChargeTime = 3f;
    [SerializeField] private int chargeMultiplier = 0;

    // ブラックホール距離変動（波状変化）
    [SerializeField] private float blackHolePointer = 0;
    private bool isIncreasing = true;

    // ==========================================
    // 移動 / ジャンプ関連
    // ==========================================
    [Header("移動 / ジャンプ")]
    [SerializeField] private float moveSpeed = 5f;

    [SerializeField] private float maxChargeTime = 2f;    // ジャンプ最大チャージ
    [SerializeField] private float minChargeTime = 0.3f;  // 最低チャージ
    [SerializeField] private float someChargeMultiplier = 3f; // チャージ倍率

    private float jumpCharge = 0f;

    public bool isMoveFlag = true; // 一時停止制御
    [SerializeField] public float jumpForce = 7f;

    // ==========================================
    // 内部参照
    // ==========================================
    [Header("内部参照")]
    private Animator anim;
    private AttackController attackController;
    private GaugeManager gauge;

    // ==========================================
    // タイマー / 攻撃遅延
    // ==========================================
    private bool isMoveStopped = false;
    private float moveStopTimer = 0f;

    private float attackInterval = 0f;
    private float attackElapsedTime = 0f;

    // ==========================================
    // 攻撃モード
    // 0: Energy
    // 1: Spin
    // ==========================================
    [Header("攻撃モード切り替え")]
    public int attackMode = 0;
    private int maxAttackMode = 1;

    private float moveStoptTime = 0;

    // ==========================================
    // Start(): 初期化
    // 流れ:
    // 1. Animator / Gauge / AttackControllerの取得
    // 2. 攻撃UIをソートして選択状態を更新
    // 3. ブラックホールポインタ生成（最初は非表示）
    // ==========================================
    private void Start()
    {
        anim = GetComponent<Animator>();
        gauge = GaugeManager.Instance;
        attackController = GetComponent<AttackController>();

        // === 攻撃UIを名前順でソート ===
        attackUis = FindObjectsByType<AttackUi>(FindObjectsSortMode.None)
            .OrderBy(x => x.gameObject.name)
            .ToArray();
        SelectAtatck(attackMode);

        // === ブラックホールポインタ生成 ===
        if (blackHolePointerPrefab != null)
        {
            blackHolePointerObj = Instantiate(blackHolePointerPrefab);
            blackHolePointerTransform = blackHolePointerObj.transform;
            blackHolePointerObj.SetActive(false); // 最初は非表示
        }
    }


    // ==========================================
    // Update(): 毎フレーム処理
    // 流れ:
    // 1. 停止中ならスキップ
    // 2. 落下処理
    // 3. スピン中なら回転処理
    // 4. 通常時は入力・移動・ジャンプ・重力
    // ==========================================
    void Update()
    {
        if (CheckMoveStop()) return;

        FallCharacter();

        if (isSpinAttackActive)
        {
            HandleSpinAttack();
        }
        else
        {
            HandleInput();
            MovePlayer();

            // 空中攻撃時は重力弱め
            ApplyGravity(isAirAttackActive ? gravity / 2 : gravity);

            JumpPlayer();
        }
    }


    // ==========================================
    // CheckMoveStop(): 一時停止中か判定
    // ==========================================
    private bool CheckMoveStop()
    {
        if (!isMoveFlag)
        {
            moveStoptTime += Time.deltaTime;

            if (moveStoptTime >= 1f)
            {
                moveStoptTime = 0f;
                isMoveFlag = true;
            }

            return true;
        }

        return false;
    }


    // ==========================================
    // HandleSpinAttack(): スピン攻撃処理
    // 流れ:
    // 1. タイマー加算
    // 2. 高速回転
    // 3. 終了判定
    // ==========================================
    private void HandleSpinAttack()
    {
        spinTimer += Time.deltaTime;
        transform.RotateAround(transform.position, Vector3.up, rotateSpeed * Time.deltaTime);

        if (spinTimer >= spinDuration)
        {
            spinTimer = 0f;
            isSpinAttackActive = false;
        }
    }


    // ==========================================
    // HandleInput(): 攻撃モード切替 & 攻撃入力
    // ==========================================
    private void HandleInput()
    {
        HandleAttackModeSwitch();

        // クールタイム処理
        if (attackInterval > 0f)
        {
            attackElapsedTime += Time.deltaTime;
            if (attackElapsedTime < attackInterval) return;

            attackElapsedTime = 0f;
            attackInterval = 0f;
        }

        HandleAttack();
    }


    // ==========================================
    // HandleAttackModeSwitch(): 攻撃モード切替
    // Q: 前 / E: 次
    // ==========================================
    private void HandleAttackModeSwitch()
    {
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown("joystick button 4"))
        {
            attackMode--;
            if (attackMode < 0) attackMode = maxAttackMode;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown("joystick button 5"))
        {
            attackMode++;
            if (attackMode > maxAttackMode) attackMode = 0;
        }

        SelectAtatck(attackMode);
    }


    // ==========================================
    // SelectAtatck(): UIの選択状態更新
    // ==========================================
    public void SelectAtatck(int AttackIndex)
    {
        for (int i = 0; i < attackUis.Length; i++)
            attackUis[i].SetSelected(i == attackMode);
    }


    // ==========================================
    // HandleAttack(): 攻撃処理
    // Z → ブラックホール（距離変動ポインタ）
    // X → チャージエネルギー or スピンアタック
    // ==========================================
    private void HandleAttack()
    {
        // === ブラックホール ===
        if (Input.GetKey(KeyCode.Z) || Input.GetKey("joystick button 0"))
        {
            PointCharg();
        }
        else if (Input.GetKeyUp(KeyCode.Z) || Input.GetKeyDown("joystick button 2"))
        {
            moveStoptTime = 0f;
            StartAttack(1f);
            isMoveFlag = false;

            attackController.SpawnBlackHole(blackHolePointer, groundOffset);

            if (blackHolePointerObj != null)
                blackHolePointerObj.SetActive(false);

            blackHolePointer = 0f;
            return;
        }

        // === エネルギーチャージ or スピン ===
        if ((Input.GetKey(KeyCode.X) || Input.GetKey("joystick button 1")) && attackMode == 0)
        {
            AttackCharg();
        }
        else if (Input.GetKeyUp(KeyCode.X) || Input.GetKeyUp("joystick button 1"))
        {
            // Energy
            if (attackMode == 0)
            {
                float chargeRatio = chargeTime / maxEnergyChargeTime;
                if (3f > gauge.currentGauge) return;

                gauge.AddPowerGauge(-3f);
                attackController.SpawnEnergyBall(chargeRatio, groundOffset);
                StartAttack(1f);
            }
            // Spin
            else if (attackMode == 1 && gauge.currentGauge >= 10f)
            {
                anim.SetInteger("Action", 0);

                gauge.AddPowerGauge(-10f);
                attackController.SpawnProjectile();
                isSpinAttackActive = true;
            }

            chargeTime = 0f;
            isCharging = false;
            return;
        }
    }


    // ==========================================
    // AttackCharg(): エネルギー攻撃チャージ処理
    // 流れ:
    // 1. ゲージが足りる場合のみ開始
    // 2. チャージ中はゲージ消費しつつ増加
    // ==========================================
    private void AttackCharg()
    {
        if (!isCharging)
        {
            if (gauge.currentGauge < 3f) return;

            isCharging = true;
            chargeTime = 0f;
        }

        if (chargeTime < maxEnergyChargeTime)
        {
            float delta = Time.deltaTime;
            gauge.AddPowerGauge(-chargeMultiplier * Time.deltaTime);

            if (gauge.currentGauge >= delta)
                chargeTime += delta;
        }
    }


    // ==========================================
    // PointCharg(): ブラックホール距離変動ポインタ処理
    // 流れ:
    // 1. 0〜8の間で波のように増減
    // 2. 前方へポインタを表示
    // ==========================================
    private void PointCharg()
    {
        // 増減（波状）
        if (isIncreasing)
        {
            blackHolePointer += 5 * Time.deltaTime;
            if (blackHolePointer >= 8) isIncreasing = false;
        }
        else
        {
            blackHolePointer -= 5 * Time.deltaTime;
            if (blackHolePointer <= 0)
            {
                blackHolePointer = 0f;
                isIncreasing = true;
            }
        }

        // === ポインタ表示 ===
        if (blackHolePointerTransform != null)
        {
            Vector3 pos =
                transform.position +
                transform.forward * blackHolePointer +
                Vector3.up * 0.5f;

            blackHolePointerTransform.position = pos;
            blackHolePointerObj.SetActive(true);
        }
    }


    // ==========================================
    // StartAttack(): 攻撃開始
    // 流れ:
    // 1. 状態を Attacking に変更
    // 2. クールタイム設定
    // 3. ResetFrom により時間後に解除
    // ==========================================
    private void StartAttack(float interval)
    {
        currentState = PlayerState.Attacking;
        anim.SetInteger("Action", 2);

        attackInterval = interval;
        attackElapsedTime = 0f;

        StartCoroutine(ResetFrom(interval));
    }


    // ==========================================
    // MovePlayer(): 移動処理
    // 流れ:
    // 1. 入力取得
    // 2. カメラ基準の方向へ移動
    // 3. 回転
    // 4. アニメーション更新
    // ==========================================
    private void MovePlayer()
    {
        if (isMoveStopped)
        {
            moveStopTimer += Time.deltaTime;
            if (moveStopTimer >= 2)
            {
                moveStopTimer = 0f;
                isMoveStopped = false;
            }
        }

        if (isAirAttackActive) return;

        float h = 0f;
        float v = 0f;

        // キー入力
        if (Input.GetKey(KeyCode.D)) h += 1f;
        if (Input.GetKey(KeyCode.A)) h -= 1f;
        if (Input.GetKey(KeyCode.W)) v += 1f;
        if (Input.GetKey(KeyCode.S)) v -= 1f;

        // コントローラー入力
        h += Input.GetAxis("Horizontal");
        v += Input.GetAxis("Vertical");

        // カメラ基準方向へ変換
        Vector3 camForward = followCamera.transform.forward;
        Vector3 camRight = followCamera.transform.right;
        camForward.y = camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 move = camRight * h + camForward * v;

        if (move.magnitude > 0.01f)
        {
            if (currentState == PlayerState.Moving)
                anim.SetInteger("Action", 1);

            float rotationSpeed = 50f;
            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);

            transform.position += move.normalized * moveSpeed * Time.deltaTime;
        }
        else
        {
            if (currentState == PlayerState.Moving)
                anim.SetInteger("Action", 0);
        }
    }


    // ==========================================
    // JumpPlayer(): ジャンプ（長押しチャージ式）
    // 流れ:
    // 1. 接地中のみチャージ可能
    // 2. Space長押しで jumpCharge 加算
    // 3. 離した瞬間、増加分から verticalVelocity を決定
    // ==========================================
    private void JumpPlayer()
    {
        if (IsGrounded)
        {
            if (Input.GetKey(KeyCode.Space) || Input.GetKey("joystick button 0"))
            {
                jumpCharge += Time.deltaTime;
                jumpCharge = Mathf.Min(jumpCharge, maxChargeTime);
            }

            if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp("joystick button 0"))
            {
                float charge = jumpCharge >= minChargeTime ? jumpCharge : 0f;
                verticalVelocity = jumpForce + charge * someChargeMultiplier;

                IsGrounded = false;
                jumpCharge = 0f;
            }
        }
    }


    // ==========================================
    // HitAnimation(): 被弾時処理
    // ==========================================
    protected override void HitAnimation()
    {
        currentState = PlayerState.Hit;
        anim.SetInteger("Action", 5);
        StartCoroutine(ResetFrom(1.0f));
    }


    // ==========================================
    // ResetFrom(): 指定時間後に Moving へ戻す
    // ==========================================
    private IEnumerator ResetFrom(float duration)
    {
        yield return new WaitForSeconds(duration);
        currentState = PlayerState.Moving;
        anim.SetInteger("Action", 0);
    }
}

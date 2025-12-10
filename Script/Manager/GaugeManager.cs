using UnityEngine.UI;
using UnityEngine;

// ==========================================
// ゲージ管理クラス（パワーゲージ / HPゲージ）
// 機能:
// - パワーゲージ増減処理
// - HPゲージ増減処理
// - UI スライダー更新
// - 初期値リセット処理
// ==========================================
public class GaugeManager : MonoBehaviour
{
    [Header("ゲージ値")]
    public float currentGauge = 0;        // 現在のパワーゲージ
    public float maxGauge = 100;          // パワーゲージ最大値
    public float PlayerHpGauge = 0;       // プレイヤーHPゲージ値

    [Header("UIスライダー")]
    [SerializeField] private Slider PowerGauge;        // パワーゲージ用スライダー
    [SerializeField] private float DefaultPowerGauge;  // 初期パワーゲージ値
    [SerializeField] private Slider HpGauge;           // HPゲージ用スライダー
    [SerializeField] private float DefaultHpGauge;     // 初期HP値

    // ==========================================
    // シングルトン
    // ==========================================
    public static GaugeManager Instance { get; private set; }


    // ==========================================
    // Awake(): シングルトン設定
    // 流れ:
    // 1. 既にインスタンスが存在 → 自分を破棄
    // 2. なければ Instance に登録
    // ==========================================
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // ==========================================
    // Start(): 初期値セット & UI反映
    // 流れ:
    // 1. 現在値をデフォルト値として保存
    // 2. スライダーに値を反映
    // ==========================================
    private void Start()
    {
        DefaultPowerGauge = currentGauge;
        DefaultHpGauge = PlayerHpGauge;
        UpdateGaugeUI();
    }

    // ==========================================
    // AddPowerGauge(): パワーゲージを加算
    // 流れ:
    // 1. currentGauge に加算
    // 2. maxGauge で上限 clamp
    // 3. UI 更新
    // ==========================================
    public void AddPowerGauge(float amount)
    {
        currentGauge = Mathf.Min(currentGauge + amount, maxGauge);
        UpdateGaugeUI();
    }

    // ==========================================
    // UsePowerGauge(): パワーゲージを消費
    // 戻り値:
    // - true : 消費成功
    // - false: ゲージ不足
    // ==========================================
    public bool UsePowerGauge(float amount)
    {
        if (currentGauge >= amount)
        {
            currentGauge -= amount;
            UpdateGaugeUI();
            return true;
        }
        return false;
    }

    // ==========================================
    // UseHpGauge(): HPゲージを消費
    // 戻り値:
    // - true : 消費成功
    // - false: ゲージ不足
    // ==========================================
    public bool UseHpGauge(float amount)
    {
        if (PlayerHpGauge >= amount)
        {
            PlayerHpGauge -= amount;
            UpdateGaugeUI();
            return true;
        }
        return false;
    }

    // ==========================================
    // HpGaugeReset(): ゲージリセット処理
    // 使用箇所:
    // - ゲーム開始時
    // - タイトル → ゲーム遷移時
    // ==========================================
    public void HpGaugeReset()
    {
        currentGauge = DefaultPowerGauge;
        PlayerHpGauge = DefaultHpGauge;
        UpdateGaugeUI();
    }

    // ==========================================
    // UpdateGaugeUI(): スライダーUIの更新処理
    // ==========================================
    public void UpdateGaugeUI()
    {
        if (PowerGauge != null)
            PowerGauge.value = currentGauge;

        if (HpGauge != null)
            HpGauge.value = PlayerHpGauge;
    }
}

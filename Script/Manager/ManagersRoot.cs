using UnityEngine;

// ==========================================
// ManagersRoot: ゲーム全体のマネージャー群のルート
// 機能:
// - ゲーム中に使う全マネージャーをこのスクリプトがアタッチされているオブジェクトに配置
// - シングルトンとして1つだけ存在させる
// - シーンを跨いでも破棄されない永続オブジェクト化
// ==========================================
public class ManagersRoot : MonoBehaviour
{
    // ==========================================
    // Instance: シングルトン参照
    // ==========================================
    public static ManagersRoot Instance { get; private set; }

    // ==========================================
    // Awake(): シングルトン初期化処理
    // 流れ:
    // 1. すでに存在する場合 → 自分を破棄（重複生成防止）
    // 2. 初回生成の場合 → Instance に登録
    // 3. DontDestroyOnLoad でシーン間で保持
    // ==========================================
    void Awake()
    {
        // すでに別のインスタンスがある → 自分は不要
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 初回作成 → 登録して永続化
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}

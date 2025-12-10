using UnityEngine;
using UnityEngine.SceneManagement;

// ==========================================
// ポーズメニュー管理クラス
// 機能:
// - ESCキーでポーズON/OFFを切り替え
// - ポーズ中にZキーでタイトルへ遷移
// - ポーズ時のUI表示管理
// - Time.timeScale を用いたゲーム停止/再開処理
// ==========================================
public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pauseUI; // ポーズメニューのパネル

    // ポーズ状態管理
    private bool isPaused = false;

    // ------------------------------------------
    // Update:
    // - 入力を毎フレーム監視
    // - ポーズ入力 / その他入力 をそれぞれ処理
    // ------------------------------------------
    void Update()
    {
        HandlePauseInput();      // ESCキー入力チェック
        HandleOtherInputs();     // ポーズ中の追加入力(Zキー)
    }

    // ------------------------------------------
    // HandlePauseInput:
    // - ESCキーが押されたらポーズ切替
    // - ポーズ中なら Resume()
    // - 非ポーズ時なら Pause()
    // ------------------------------------------
    void HandlePauseInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    // ------------------------------------------
    // HandleOtherInputs:
    // - ポーズ中に Zキーが押されたら Quit() 実行
    // ------------------------------------------
    void HandleOtherInputs()
    {
        if (isPaused && Input.GetKeyDown(KeyCode.Z))
        {
            Quit();
        }
    }

    // ------------------------------------------
    // Pause:
    // - ポーズUIを表示
    // - Time.timeScale = 0f でゲーム停止
    // - isPaused を true に変更
    // ------------------------------------------
    public void Pause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    // ------------------------------------------
    // Resume:
    // - ポーズUIを非表示
    // - Time.timeScale = 1f でゲーム再開
    // - isPaused を false に変更
    // ------------------------------------------
    public void Resume()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    // ------------------------------------------
    // Quit:
    // - 時間を再開状態に戻してから
    // - タイトルシーンへ遷移
    // ------------------------------------------
    public void Quit()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SceneLoadManager.Instance?.LoadScene("TitleScene");
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

// ==========================================
// UI 管理クラス
// 機能:
// - シーン名に応じて UI の表示切替を行う
// - タイトル / ゲームプレイ / ゲームオーバー / ゲームクリア UI を制御
// - タイトル画面のカーソル位置更新を担当
// ==========================================
public class UIManager : MonoBehaviour
{
    [Header("UIオブジェクト")]
    [SerializeField] private GameObject titleUI;        // タイトル画面UI
    [SerializeField] private GameObject gameplayUI;     // ゲームプレイ画面UI
    [SerializeField] private GameObject gameOverUI;     // ゲームオーバー画面UI
    [SerializeField] private GameObject gameClearUI;    // ゲームクリア画面UI

    [Header("タイトルUI")]
    [SerializeField] private GameObject[] titleOptions; // 0: Start, 1: Guide
    [SerializeField] private GameObject cursor;         // タイトルカーソル

    // ==========================================
    // Awake(): 初期化処理
    // 流れ:
    // 1. 念のため全 UI を非表示にする
    // 2. SceneManager.sceneLoaded に OnSceneLoaded を登録
    // ==========================================
    void Awake()
    {
        titleUI?.SetActive(false);
        gameplayUI?.SetActive(false);
        gameOverUI?.SetActive(false);
        gameClearUI?.SetActive(false);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // ==========================================
    // OnDestroy(): イベント解除
    // ==========================================
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // ==========================================
    // OnSceneLoaded(): シーンロード時の UI 切替処理
    // 流れ:
    // 1. 全 UI を非表示
    // 2. scene.name に応じて該当 UI を表示
    // ==========================================
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 一旦すべて非表示にする
        titleUI?.SetActive(false);
        gameplayUI?.SetActive(false);
        gameOverUI?.SetActive(false);
        gameClearUI?.SetActive(false);

        switch (scene.name)
        {
            case "TitleScene":
                titleUI?.SetActive(true);
                break;

            case "GameGuideScene":
                // ガイドシーンは特別な UI を持たない想定（必要なら追加）
                break;

            case "GameplayScene":
                gameplayUI?.SetActive(true);
                break;

            case "GameOverScene":
                gameOverUI?.SetActive(true);
                break;

            case "GameClearScene":
                gameClearUI?.SetActive(true);
                break;
        }
    }

    // ==========================================
    // UpdateTitleCursor(int selectedIndex)
    // 機能:
    // - タイトル画面で選択中の項目に合わせてカーソル位置を移動
    //
    // 流れ:
    // 1. 選択肢 titleOptions[selectedIndex] の anchoredPosition を取得
    // 2. その横位置にカーソルを移動（X を -400 移動）
    // ==========================================
    public void UpdateTitleCursor(int selectedIndex)
    {
        RectTransform cursorRect = cursor.GetComponent<RectTransform>();
        RectTransform optionRect = titleOptions[selectedIndex].GetComponent<RectTransform>();

        // 選択肢の位置から左へ 400px オフセット
        Vector2 newPos = optionRect.anchoredPosition + new Vector2(-400f, 0);
        cursorRect.anchoredPosition = newPos;
    }
}

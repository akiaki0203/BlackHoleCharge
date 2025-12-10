using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// ==========================================
// シーン管理クラス
// 機能:
// - シーンロード・遷移管理
// - タイトル / ガイド / ゲームプレイ / クリア / オーバー画面制御
// - ゲームクリア・ゲームオーバーの状態管理
// - 入力遅延処理（シーン切り替え直後の誤入力防止）
// - タイトル画面の選択カーソル操作
// ==========================================
public class SceneLoadManager : MonoBehaviour
{
    // ==========================================
    // 入力関連
    // ==========================================
    [Header("入力関連")]
    private float inputDelay = 0.5f; // シーン切り替え後の入力受付遅延
    private float inputTimer = 0f;

    // ==========================================
    // タイトル画面選択状態
    // 0: Start / 1: Guide
    // 上下キーで選択
    // ==========================================
    [Header("タイトル選択")]
    private int selectedIndex = 0;
    private KeyCode[] moveKeys = { KeyCode.S, KeyCode.W, KeyCode.UpArrow, KeyCode.DownArrow };

    // ==========================================
    // シーン・状態管理
    // ==========================================
    [Header("状態管理")]
    [SerializeField] private string currentScene;
    [SerializeField] private bool gameClearRequested = false;
    [SerializeField] private bool gameOverRequested = false;

    private UIManager uiManager;

    public static event Action<string> OnSceneChanged;
    public static SceneLoadManager Instance { get; private set; }

    // ==========================================
    // Awake(): シングルトン設定・初期化
    // 流れ:
    // 1. Instance を設定（重複なら破棄）
    // 2. UIManager 取得
    // 3. シーン読み込みイベント登録
    // 4. 現在のシーン名を保存
    // ==========================================
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        uiManager = FindObjectOfType<UIManager>();
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
        currentScene = SceneManager.GetActiveScene().name;
    }

    // ==========================================
    // OnDestroy(): イベント解除
    // ==========================================
    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // ==========================================
    // シーン読み込み後の処理
    // 流れ:
    // 1. currentScene を更新
    // 2. イベント通知
    // 3. GameplayScene なら各フラグ初期化
    // 4. TitleScene なら選択カーソルを初期化
    // ==========================================
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentScene = scene.name;
        OnSceneChanged?.Invoke(currentScene);

        if (currentScene == "GameplayScene")
        {
            gameClearRequested = false;
            gameOverRequested = false;
        }

        if (currentScene == "TitleScene")
            selectedIndex = 0;
    }

    // ==========================================
    // Update(): シーンごとの入力処理
    // 入力遅延 inputDelay 経過後に入力受付
    // ==========================================
    void Update()
    {
        inputTimer += Time.unscaledDeltaTime;
        if (inputTimer < inputDelay) return;

        switch (currentScene)
        {
            case "TitleScene":
                HandleTitleInput();
                break;

            case "GameGuideScene":
                if (Input.anyKeyDown)
                    LoadScene("TitleScene");
                break;

            case "GameplayScene":
                // ゲームクリア → ゲームクリア画面へ
                if (gameClearRequested && !gameOverRequested)
                {
                    LoadScene("GameClearScene");
                    gameOverRequested = false;
                }
                // ゲームオーバー → ゲームオーバー画面へ
                else if (gameOverRequested)
                {
                    LoadScene("GameOverScene");
                    gameClearRequested = false;
                }
                break;

            case "GameClearScene":
            case "GameOverScene":
                // どのキーでもタイトルに戻る
                if (Input.anyKeyDown)
                {
                    gameClearRequested = false;
                    gameOverRequested = false;
                    LoadScene("TitleScene");
                }
                break;
        }
    }

    // ==========================================
    // タイトル画面の入力処理
    // 機能:
    // - 上下キーで Start / Guide を選択
    // - 上下キー以外のキーで決定
    // ==========================================
    private void HandleTitleInput()
    {
        // === 上下移動（選択切り替え） ===
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex = Mathf.Max(0, selectedIndex - 1);
            UpdateCursor();
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedIndex = Mathf.Min(1, selectedIndex + 1);
            UpdateCursor();
        }

        // === 決定（移動キー以外のキー） ===
        if (Input.anyKeyDown && !IsMoveKeyPressed())
        {
            GaugeManager.Instance.HpGaugeReset();

            if (selectedIndex == 0)
                LoadScene("GameplayScene");
            else
                LoadScene("GameGuideScene");
        }
    }

    // 移動キーが押されたか判定
    private bool IsMoveKeyPressed()
    {
        foreach (var key in moveKeys)
        {
            if (Input.GetKeyDown(key)) return true;
        }
        return false;
    }

    // UIカーソル更新処理
    private void UpdateCursor()
    {
        if (uiManager != null)
        {
            uiManager.UpdateTitleCursor(selectedIndex);
        }
        Debug.Log("Selected Index: " + selectedIndex);
    }

    // ==========================================
    // シーン遷移
    // ==========================================
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // ==========================================
    // ゲームクリア / ゲームオーバー受付
    // コルーチンで遅延を入れ、誤判定や重複遷移を防止
    // ==========================================
    public void SetGameClearFlag(bool value)
    {
        if (!gameOverRequested)
            StartCoroutine(GameClearSequence(2f, value));
    }

    public void SetGameOverFlag(bool value)
    {
        if (!gameClearRequested)
            StartCoroutine(GameOverSequence(1f, value));
    }

    private IEnumerator GameClearSequence(float duration, bool value)
    {
        yield return new WaitForSeconds(duration);
        gameClearRequested = value;
    }

    private IEnumerator GameOverSequence(float duration, bool value)
    {
        yield return new WaitForSeconds(duration);
        gameOverRequested = value;
    }

    // ==========================================
    // 現在シーン名取得
    // ==========================================
    public string GetCurrentSceneName()
    {
        return currentScene;
    }
}

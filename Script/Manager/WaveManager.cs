using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

// ==========================================
// 敵の配置パターン定義
// 機能:
// - SpawnGroup で指定する敵配置方法の種類
// ==========================================
public enum SpawnPattern
{
    Circle,         // 円形に配置
    VerticalLine,   // 縦方向に一直線に配置
    HorizontalLine  // 横方向に一直線に配置
}

// ==========================================
// WaveData: 1Wave分の設定
// 機能:
// - 1つのWave内に複数の出現グループを保持
// - 各グループごとに敵Prefab・配置方式などを設定
// ==========================================
[System.Serializable]
public class WaveData
{
    [Header("このWaveに含まれる配置グループ一覧")]
    public SpawnGroup[] spawnGroups;
}

// ==========================================
// SpawnGroup: グループ単位の敵配置
// 機能:
// - 複数の敵Prefabをまとめて管理
// - 配置パターン・中心座標・間隔などを設定
// - 一斉スポーン or 順番スポーンが選択可能
// ==========================================
[System.Serializable]
public class SpawnGroup
{
    [Header("このグループで出現させる敵プレハブ一覧")]
    public GameObject[] enemies;

    [Header("敵の配置パターン")]
    public SpawnPattern spawnPattern = SpawnPattern.Circle;

    [Header("配置の中心座標")]
    public Vector3 centerPosition = Vector3.zero;

    [Header("円形配置時の半径")]
    public float radius = 5f;

    [Header("直線配置時の間隔")]
    public float spacing = 2f;

    [Header("全て同時にスポーンさせるか（true=一斉、false=順番に）")]
    public bool isSpawnAllAtOnce = true;

    [Header("順番にスポーンさせる場合の間隔（秒）")]
    public float spawnInterval = 1f;
}

// ==========================================
// WaveManager: Wave全体の管理クラス
// 機能:
// - Wave順に敵を生成
// - 各Wave終了（敵全滅）を検知
// - シーン切り替えに応じて開始・停止
// - 最終Wave終了後にゲームクリアを通知
// ==========================================
public class WaveManager : MonoBehaviour
{
    [Header("ステージ全体のWave設定リスト")]
    public WaveData[] waveList;

    private List<GameObject> currentEnemies = new List<GameObject>();

    [Header("Waveクリア後に次のWaveが始まるまでの遅延時間")]
    public float waveClearDelay = 5f;

    private Coroutine waveRoutine = null;

    // ==========================================
    // Awake(): SceneLoadManagerのイベント登録
    // 流れ:
    // 1. SceneLoadManager.OnSceneChanged に登録
    // ==========================================
    void Awake()
    {
        SceneLoadManager.OnSceneChanged += OnSceneChanged;
    }

    // ==========================================
    // OnDestroy / OnEnable / OnDisable
    // 機能:
    // - シーン破棄や無効化時にイベント解除
    // - 重複登録を避ける
    // ==========================================
    void OnDestroy()
    {
        SceneLoadManager.OnSceneChanged -= OnSceneChanged;
    }
    void OnEnable()
    {
        SceneLoadManager.OnSceneChanged += OnSceneChanged;
    }
    void OnDisable()
    {
        SceneLoadManager.OnSceneChanged -= OnSceneChanged;
    }

    // ==========================================
    // OnSceneChanged(sceneName)
    // 機能:
    // - GameplaySceneならWave開始
    // - それ以外のシーンならWave停止
    // 流れ:
    // 1. Scene名チェック
    // 2. GameplayScene: Wave初期化＋開始
    // 3. その他Scene: Wave破棄＋Routine停止
    // ==========================================
    void OnSceneChanged(string sceneName)
    {
        TMP_Text text = GetComponentInChildren<TextMeshProUGUI>();

        if (sceneName == "GameplayScene")
        {
            enabled = true;
            ResetWave();
            StartWave();
        }
        else
        {
            if (text != null)
                text.text = "";

            enabled = false;
            ResetWave();

            if (waveRoutine != null)
            {
                StopCoroutine(waveRoutine);
                waveRoutine = null;
            }
        }
    }

    // ==========================================
    // StartWave()
    // 機能:
    // - Wave生成処理のコルーチンを開始
    // ==========================================
    private void StartWave()
    {
        if (waveRoutine == null)
        {
            waveRoutine = StartCoroutine(SpawnWaves());
        }
    }

    // ==========================================
    // ResetWave()
    // 機能:
    // - シーン切替などで既存敵を全削除
    // ==========================================
    private void ResetWave()
    {
        foreach (var enemy in currentEnemies)
        {
            if (enemy != null) Destroy(enemy);
        }
        currentEnemies.Clear();
    }

    // ==========================================
    // SpawnWaves(): Wave進行メイン処理
    // 流れ:
    // 1. waveListの先頭から順にWaveを処理
    // 2. Wave中のSpawnGroupを順次スポーン
    // 3. Waveの敵が全滅するまで待機
    // 4. 次のWaveへ進む
    // 5. 最終Wave終了でゲームクリア
    // ==========================================
    private IEnumerator SpawnWaves()
    {
        for (int waveIndex = 0; waveIndex < waveList.Length; waveIndex++)
        {
            TMP_Text text = GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
                text.text = $"Wave {waveIndex + 1}/{waveList.Length}";

            WaveData wave = waveList[waveIndex];
            Debug.Log($"Wave {waveIndex + 1} 開始");

            currentEnemies.Clear();

            // ------------- グループ単位の敵生成処理 -------------
            foreach (var group in wave.spawnGroups)
            {
                int enemyCount = group.enemies.Length;

                if (group.isSpawnAllAtOnce)
                {
                    // 全敵を一斉スポーン
                    for (int i = 0; i < enemyCount; i++)
                    {
                        Vector3 spawnPos = CalculateSpawnPosition(group, i, enemyCount);
                        GameObject enemy = Instantiate(group.enemies[i], spawnPos, group.enemies[i].transform.rotation);
                        currentEnemies.Add(enemy);
                    }
                }
                else
                {
                    // 順番にスポーン
                    for (int i = 0; i < enemyCount; i++)
                    {
                        Vector3 spawnPos = CalculateSpawnPosition(group, i, enemyCount);
                        GameObject enemy = Instantiate(group.enemies[i], spawnPos, group.enemies[i].transform.rotation);
                        currentEnemies.Add(enemy);

                        yield return new WaitForSeconds(group.spawnInterval);
                    }
                }
            }

            // --------- Wave終了（敵全滅）まで待つ ---------
            yield return StartCoroutine(WaitForEnemiesToBeCleared());

            Debug.Log($"Wave {waveIndex + 1} 終了");

            yield return new WaitForSeconds(waveClearDelay);
        }

        Debug.Log("すべてのWaveが終了しました");
        SceneLoadManager.Instance.SetGameClearFlag(true);
    }

    // ==========================================
    // WaitForEnemiesToBeCleared()
    // 機能:
    // - currentEnemies の中から全て消えるまで待機
    // 流れ:
    // 1. nullになった敵（破壊済み）をリストから除去
    // 2. リストが0になったら終了
    // ==========================================
    private IEnumerator WaitForEnemiesToBeCleared()
    {
        while (true)
        {
            currentEnemies.RemoveAll(e => e == null);

            if (currentEnemies.Count == 0)
            {
                Debug.Log("すべての敵が倒されました！");
                break;
            }

            yield return null;
        }
    }

    // ==========================================
    // CalculateSpawnPosition()
    // 機能:
    // - 敵の配置パターンに基づき生成位置を算出
    // 流れ:
    // 1. patternに応じて座標オフセットを計算
    // 2. centerPositionを基準に加算
    // ==========================================
    private Vector3 CalculateSpawnPosition(SpawnGroup group, int index, int total)
    {
        Vector3 spawnPos = group.centerPosition;

        switch (group.spawnPattern)
        {
            case SpawnPattern.Circle:
                float angle = index * Mathf.PI * 2f / total;
                spawnPos += new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * group.radius;
                break;

            case SpawnPattern.VerticalLine:
                spawnPos += new Vector3(0, 0, index * group.spacing);
                break;

            case SpawnPattern.HorizontalLine:
                spawnPos += new Vector3(index * group.spacing, 0, 0);
                break;
        }

        return spawnPos;
    }
}

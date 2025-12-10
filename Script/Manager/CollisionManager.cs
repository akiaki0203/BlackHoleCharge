using UnityEngine;
using System.Collections.Generic;


// ==========================================
// 衝突管理クラス（CollisionManager）
// 機能:
// - キャラクター、攻撃、吸引オブジェクトの登録/解除
// - 空間グリッドによる効率的な衝突判定
// - 地面接地判定
// - 攻撃ヒット判定
// - プレイヤー・敵の衝突処理
// ==========================================
public class CollisionManager : MonoBehaviour
{
    [Header("参照")]
    public GroundController ground;    // 地面（接地判定用）

    [Header("登録リスト")]
    public List<CharacterBase> characters = new List<CharacterBase>();       // キャラクター
    public List<AttackObjectBase> attackObjects = new List<AttackObjectBase>(); // 攻撃オブジェクト
    public List<SuctionObjectBase> suctionObjects = new List<SuctionObjectBase>(); // 吸引オブジェクト

    [Header("衝突処理間隔")]
    [SerializeField] private int checkInterval = 0; // 何フレームごとに判定するか
    [SerializeField] private int frameCounter = 0;

    public static CollisionManager Instance { get; private set; }

    [Header("空間グリッド設定")]
    [SerializeField] private float gridSize = 5f; // 1セルの大きさ
    private Dictionary<Vector2Int, List<MonoBehaviour>> grid = new Dictionary<Vector2Int, List<MonoBehaviour>>();

    private List<MonoBehaviour> tmpNearby = new List<MonoBehaviour>(64);

    // ==========================================
    // Awake(): シングルトン処理
    // 流れ:
    // 1. 既に存在するなら自分を削除
    // 2. Instance に登録し DontDestroyOnLoad
    // ==========================================
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    // ==========================================
    // Register / Unregister（重複登録防止）
    // ==========================================
    private void Register<T>(T obj, List<T> list) where T : MonoBehaviour
    {
        if (!list.Contains(obj))
            list.Add(obj);
    }

    private void Unregister<T>(T obj, List<T> list) where T : MonoBehaviour
    {
        if (list.Contains(obj))
            list.Remove(obj);
    }

    // キャラ
    public void RegisterCharacter(CharacterBase character) => Register(character, characters);
    public void UnregisterCharacter(CharacterBase character) => Unregister(character, characters);

    // 攻撃
    public void RegisterAttackobject(AttackObjectBase attackObject) => Register(attackObject, attackObjects);
    public void UnregisterAttackobject(AttackObjectBase attackObject) => Unregister(attackObject, attackObjects);

    // 吸引
    public void RegisterSuctionObject(SuctionObjectBase suctionObject) => Register(suctionObject, suctionObjects);
    public void UnregisterSuctionObject(SuctionObjectBase suctionObject) => Unregister(suctionObject, suctionObjects);

    // ==========================================
    // Update(): フレーム更新
    // 流れ:
    // 1. checkInterval に応じてスキップ
    // 2. nullの掃除
    // 3. 空間グリッド構築
    // 4. 地面判定
    // 5. 吸引判定
    // 6. 攻撃判定
    // 7. プレイヤー＆敵判定
    // ==========================================
    void Update()
    {
        frameCounter++;
        if (frameCounter < checkInterval) return;
        frameCounter = 0;

        CleanUpNulls(characters);
        CleanUpNulls(attackObjects);
        CleanUpNulls(suctionObjects);

        BuildSpatialGrid();
        HandleGroundCollision();
        HandleSuctionCollisions();
        HandleAttackCollision();
        HandlePlayerEnemyCollision();
    }

    // ==========================================
    // nullオブジェクト削除処理
    // ==========================================
    private void CleanUpNulls<T>(List<T> list) where T : MonoBehaviour
    {
        for (int i = list.Count - 1; i >= 0; i--)
            if (list[i] == null) list.RemoveAt(i);
    }

    // ==========================================
    // 空間グリッド構築
    // 目的:
    // - 衝突判定対象を近隣セルのみに絞り高速化
    // ==========================================
    private void BuildSpatialGrid()
    {
        grid.Clear();

        void AddToGrid(MonoBehaviour obj)
        {
            Vector2Int key = new Vector2Int(
                Mathf.FloorToInt(obj.transform.position.x / gridSize),
                Mathf.FloorToInt(obj.transform.position.z / gridSize)
            );

            if (!grid.TryGetValue(key, out var list))
                grid[key] = list = new List<MonoBehaviour>();

            list.Add(obj);
        }

        foreach (var c in characters) if (c != null) AddToGrid(c);
        foreach (var a in attackObjects) if (a != null) AddToGrid(a);
        foreach (var s in suctionObjects) if (s != null) AddToGrid(s);
    }

    // ==========================================
    // GetNearbyObjects(): 近隣セルのオブジェクト取得
    // ==========================================
    private List<MonoBehaviour> GetNearbyObjects(MonoBehaviour obj)
    {
        tmpNearby.Clear();
        Vector2Int key = new Vector2Int(
            Mathf.FloorToInt(obj.transform.position.x / gridSize),
            Mathf.FloorToInt(obj.transform.position.z / gridSize)
        );

        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                Vector2Int neighborKey = new Vector2Int(key.x + x, key.y + z);
                if (grid.TryGetValue(neighborKey, out var list))
                    tmpNearby.AddRange(list);
            }

        return tmpNearby;
    }

    // ==========================================
    // HandleGroundCollision(): 地面接地判定
    // 仕様:
    // - XZ が範囲外 → 空中扱い
    // - 空中のキャラのみ Y軸で接地チェック
    // ==========================================
    private void HandleGroundCollision()
    {
        if (ground == null) return;

        Vector3 boxCenter = ground.GetPosition();
        Vector3 boxSize = ground.GetSize();

        foreach (var c in characters)
        {
            if (c == null) continue;

            Vector3 pos = c.GetPosition();

            bool insideXZ =
                Mathf.Abs(pos.x - boxCenter.x) <= boxSize.x / 2 &&
                Mathf.Abs(pos.z - boxCenter.z) <= boxSize.z / 2;

            if (!insideXZ)
            {
                c.hasAir = true;
                c.SetGrounded(false);
                continue;
            }

            if (c.hasAir)
            {
                bool groundedY = HitController.CheckSphereBoxCollision(
                    pos, c.GetcollisionRadius(), boxCenter, boxSize);

                c.SetGrounded(groundedY);
            }
        }
    }

    // ==========================================
    // HandleSuctionCollisions(): 吸引判定
    // BlackHole:
    // - 吸引範囲内ならフラグをセット
    //
    // SuctionEnergyObject:
    // - プレイヤーが取得したらゲージ加算
    // ==========================================
    private void HandleSuctionCollisions()
    {
        foreach (var s in suctionObjects)
        {
            var nearby = GetNearbyObjects(s);

            // BlackHole の処理
            if (s is BlackHole bh)
            {
                foreach (var obj in nearby)
                {
                    if (obj is SuctionEnergyObject item)
                    {
                        bool inRange = HitController.IsWithinDistance(
                            bh.transform.position, item.transform.position, bh.suctionRange);

                        bh.SetTargetInRange(item, inRange);
                    }

                    if (obj is EnemyCharacter enemy)
                    {
                        bool inRange = HitController.IsWithinDistance(
                            bh.transform.position, enemy.transform.position, bh.suctionRange * 0.5f);

                        bh.SetEnemyInRange(enemy, inRange);
                    }
                }
            }

            // エネルギー取得処理
            if (s is SuctionEnergyObject itemObj)
            {
                foreach (var obj in nearby)
                {
                    if (obj is PlayerCharacter player)
                    {
                        bool hit = HitController.CheckCircleCollision(
                            player.GetPosition(), player.GetcollisionRadius(),
                            itemObj.transform.position, itemObj.collisionRadius);

                        if (hit)
                        {
                            GaugeManager.Instance.AddPowerGauge(5);
                            Destroy(itemObj.gameObject);
                        }
                    }
                }
            }
        }
    }

    // ==========================================
    // HandleAttackCollision(): 攻撃判定
    // 仕様:
    // - 近隣セルのみチェック
    // - Box / Sphere の形状に応じて判定
    // ==========================================
    private void HandleAttackCollision()
    {
        foreach (var attack in attackObjects)
        {
            var nearby = GetNearbyObjects(attack);

            foreach (var obj in nearby)
            {
                if (obj is CharacterBase c && c != attack.Owner && c is EnemyCharacter)
                {
                    bool hit = false;

                    switch (attack.hitShape)
                    {
                        case HitShape.Box:
                            hit = HitController.CheckOBBSphereCollision(
                                c.GetPosition(), c.GetcollisionRadius(),
                                attack.transform.position,
                                attack.transform.lossyScale,
                                attack.transform.rotation);
                            break;

                        case HitShape.Sphere:
                            hit = HitController.CheckCircleCollision(
                                c.GetPosition(), c.GetcollisionRadius(),
                                attack.GetPosition(), attack.GetRadius());
                            break;
                    }

                    if (hit)
                    {
                        attack.OnHit(c);
                        c.OnHit(attack);
                    }
                }
            }
        }
    }

    // ==========================================
    // HandlePlayerEnemyCollision():
    // プレイヤー ↔ 敵、敵 ↔ 敵の衝突
    // 流れ:
    // 1. プレイヤーと敵の球判定 → OnHit
    // 2. 敵同士の押し戻し処理
    // ==========================================
    private void HandlePlayerEnemyCollision()
    {
        PlayerCharacter player = null;
        List<EnemyCharacter> enemies = new List<EnemyCharacter>();

        foreach (var c in characters)
        {
            if (c is PlayerCharacter p) player = p;
            else if (c is EnemyCharacter e) enemies.Add(e);
        }

        if (player == null) return;

        // プレイヤー ↔ 敵
        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;

            if (HitController.CheckCircleCollision(
                player.GetPosition(), player.GetcollisionRadius(),
                enemy.GetPosition(), enemy.GetcollisionRadius()))
            {
                player.OnHit(enemy);
                enemy.OnHit(player);
            }
        }

        // 敵同士の押し戻し
        for (int i = 0; i < enemies.Count; i++)
        {
            for (int j = i + 1; j < enemies.Count; j++)
            {
                var eA = enemies[i];
                var eB = enemies[j];
                if (eA == null || eB == null) continue;

                Vector3 diff = eA.transform.position - eB.transform.position;
                Vector3 flat = new Vector3(diff.x, 0, diff.z);
                float dist = flat.magnitude;

                float minDist = eA.GetcollisionRadius() + eB.GetcollisionRadius();

                if (dist < minDist && dist > 0f)
                {
                    Vector3 dir = flat / dist;
                    float overlap = minDist - dist;

                    Vector3 correction = dir * (overlap * 0.5f);
                    eA.transform.position += correction;
                    eB.transform.position -= correction;
                }
            }
        }
    }

#if UNITY_EDITOR
    // ==========================================
    // Gizmos描画（エディタ可視化）
    // - グリッドの境界
    // - 各オブジェクトの位置
    // ==========================================
    void OnDrawGizmos()
    {
        if (grid == null || grid.Count == 0) return;

        Gizmos.color = Color.green;
        foreach (var kvp in grid)
        {
            Vector2Int key = kvp.Key;
            Vector3 center = new Vector3(
                key.x * gridSize + gridSize / 2f,
                0f,
                key.y * gridSize + gridSize / 2f
            );

            Vector3 size = new Vector3(gridSize, 0.1f, gridSize);
            Gizmos.DrawWireCube(center, size);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(center + Vector3.up * 0.5f, kvp.Value.Count.ToString());
#endif
        }

        Gizmos.color = Color.red;
        foreach (var c in characters) if (c != null) Gizmos.DrawSphere(c.transform.position, 0.2f);
        foreach (var a in attackObjects) if (a != null) Gizmos.DrawSphere(a.transform.position, 0.2f);
        foreach (var s in suctionObjects) if (s != null) Gizmos.DrawSphere(s.transform.position, 0.2f);
    }
#endif
}

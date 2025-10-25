using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;      // 出す敵のPrefab
    public float spawnXMin = -7f;       // X位置の最小
    public float spawnXMax = 7f;        // X位置の最大
    public float spawnY = 6f;           // 出現Y位置
    public float moveToY = 4f;          // 移動先Y
    public float moveSpeed = 2f;        // 移動速度
    public float minSpawnTime = 1f;     // 次の敵出現最短時間
    public float maxSpawnTime = 3f;     // 次の敵出現最大時間

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    System.Collections.IEnumerator SpawnLoop()
    {
        while (true)
        {
            float wait = Random.Range(minSpawnTime, maxSpawnTime);
            yield return new WaitForSeconds(wait);

            // ランダムX位置で生成
            float spawnX = Random.Range(spawnXMin, spawnXMax);
            GameObject enemy = Instantiate(enemyPrefab, new Vector3(spawnX, spawnY, 0), Quaternion.identity);

            // EnemyMover をつけて y=4 まで移動させる
            EnemyMover mover = enemy.AddComponent<EnemyMover>();
            mover.targetY = moveToY;
            mover.speed = moveSpeed;
            // Enemy コンポーネントを取得してセット
            Enemy enemyComp = enemy.GetComponent<Enemy>();
            mover.enemy = enemyComp;
        }
    }
}
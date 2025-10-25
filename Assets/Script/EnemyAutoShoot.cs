using UnityEngine;

public class EnemyAutoShoot : MonoBehaviour
{
    public GameObject bulletPrefab;      // 敵弾Prefab
    public Transform gunPoint;           // 射撃位置オブジェクト
    public float shootInterval = 1f;     // 射撃間隔
    public float bulletSpeed = 5f;       // 弾の速さ
    public int diffusion = 20;//弾のブレ幅
    private float shootTimer = 0f;
    private Transform player;
    public Enemy enemy;
    void Start()
    {
        // シーン内の Player を取得
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null || enemy.isMoving) return;  // 前進中は射撃しない
        if (player == null) return;

        shootTimer += Time.deltaTime;
        if (shootTimer >= shootInterval)
        {
            Shoot();
            shootTimer = 0f;
        }
    }

    void Shoot()
    {
        // 弾を生成（最初は0回転で生成しておく）
        GameObject bullet = Instantiate(bulletPrefab, gunPoint.position, Quaternion.identity);

        // Player 方向ベクトル
        Vector3 dir = (player.position - gunPoint.position).normalized;

        // 弾の向きを dir に合わせる + 180度回転
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg+180 ;
        angle += Random.Range(-diffusion, diffusion); // ブレを追加
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        // 弾の移動方向は dir
        bullet.GetComponent<EnemyBulletMover>().Init(dir);
    }
}

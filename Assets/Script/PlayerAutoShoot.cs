using UnityEngine;

public class PlayerAutoShoot : MonoBehaviour
{
    public GameObject bulletPrefab;       // PlayerBullet prefab
    public Transform[] gunPoints;         // 2つの射撃位置
    public float shootInterval = 0.25f;   // 発射間隔
    public float bulletSpeed = 10f;       // 弾の速さ（BulletMoverで使用）

    private float shootTimer = 0f;
    public bool canShoot = true;
    private GameObject pp;
    private BulletMover bm;

    void Update()
    {
        if (!canShoot) return;
        shootTimer += Time.deltaTime;

        if (shootTimer >= shootInterval)
        {
            Shoot();
            shootTimer = 0f;
        }
    }

    void Shoot()
    {
        foreach (Transform gp in gunPoints)
        {
            // ワールド座標で-90°回転させて生成（親なし）
           pp=Instantiate(bulletPrefab, gp.position, Quaternion.Euler(0, 0, -90f), null);
            bm = pp.GetComponent<BulletMover>();
            bm.speed = bulletSpeed;
        }
    }
}
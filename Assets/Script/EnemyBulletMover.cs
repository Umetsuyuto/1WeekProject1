using UnityEngine;

public class EnemyBulletMover : MonoBehaviour
{
    public float speed = 5f;       // 弾の速さ
    private Vector3 moveDir;       // 移動方向

    // 発射時に向きをセット
    public void Init(Vector3 dir)
    {
        moveDir = dir.normalized;
    }

    void Update()
    {
        transform.position += moveDir * speed * Time.deltaTime;

        // 画面外チェック（必要に応じて範囲を調整）
        if (Mathf.Abs(transform.position.x) > 20f || Mathf.Abs(transform.position.y) > 20f)
        {
            Destroy(gameObject);
        }
    }
}

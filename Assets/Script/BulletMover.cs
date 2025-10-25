using UnityEngine;

public class BulletMover : MonoBehaviour
{
    public float speed = 10f;      // ’e‚Ì‘¬“x
    public float maxY = 10f;       // ‰æ–ÊŠO”»’è

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
        // ‰æ–ÊŠO‚È‚çíœ
        if (transform.position.y > maxY)
        {
            Destroy(gameObject);
        }
    }
}

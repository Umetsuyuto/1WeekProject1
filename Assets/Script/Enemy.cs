using UnityEngine;

public class Enemy : MonoBehaviour
{
    public bool isMoving { get; private set; } = true;  // ‘Oi’†‚©‚Ç‚¤‚©
    public bool isDead { get; private set; } = false;  // €‚ñ‚¾‚©‚Ç‚¤‚©
    public AudioClip enemyDeadSE;

    void PlayDeathSE()//€–SSE€”õ
    {
        if (enemyDeadSE == null) return;

        GameObject obj = new GameObject("EnemySE");
        AudioSource src = obj.AddComponent<AudioSource>();
        src.clip = enemyDeadSE;
        src.volume = 0.6f;
        src.spatialBlend = 0f;  // š 2D‰»i‹——£Œ¸Š‚È‚µj
        src.Play();
        Destroy(obj, enemyDeadSE.length);
    }
    public void SetMoving(bool moving)
    {
        isMoving = moving;
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (isMoving) return;
        if (col.CompareTag("PlayerBullet"))
        {
            isDead = true;
            if (ScoreManager.Instance)
            {
                ScoreManager.Instance.AddScore();
            }
            PlayDeathSE();//€–SSEÄ¶
            // ’e‚ğÁ‚·
            Destroy(col.gameObject);

            // “G©g‚àÁ‚·
            Destroy(gameObject);
        }
    }
}
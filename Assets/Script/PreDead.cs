using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PreDead : MonoBehaviour
{
    public int maxLife = 3;
    private int currentLife;

    public float invincibleTime = 1f;
    private bool isInvincible = false;
    [SerializeField] AudioSource audioSource;

    public bool IsDead { get; private set; } = false;

    [Header("当たり判定の円オブジェクト")]
    public GameObject hitCircle;

    private float originalAlpha = 1f; // 元の透明度を記録

    [Header("ライフ表示Image配列")]
    public Image[] lifeImages;  // 配列にして1ライフごとにImageを対応

    void Start()
    {
        currentLife = maxLife;

        // hitCircle の元の透明度を保存
        if (hitCircle != null)
        {
            var sr = hitCircle.GetComponent<SpriteRenderer>();
            if (sr != null)
                originalAlpha = sr.color.a;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDead || isInvincible) return;

        if (other.CompareTag("EnemyBullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }

    void TakeDamage(int damage)
    {
        if (audioSource != null)
            audioSource.Play(); //ダメージSE再生

        currentLife -= damage;
        UpdateLifeUI();

        if (currentLife <= 0)
        {
            currentLife = 0;
            IsDead = true;

            // 当たり判定の円を透明に
            if (hitCircle != null)
            {
                var sr = hitCircle.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Color c = sr.color;
                    c.a = 0f;
                    sr.color = c;
                }
            }

            // ライフUIも全部消す
            foreach (var img in lifeImages)
                img.gameObject.SetActive(false);
            SceneManager.LoadScene("GameOver");
        }
        else
        {
            StartCoroutine(InvincibleCoroutine());
        }
    }

    private IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;

        // 円を透明にする
        if (hitCircle != null)
        {
            var sr = hitCircle.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 0f;
                sr.color = c;
            }
        }

        yield return new WaitForSeconds(invincibleTime);

        // 無敵終了 → 元の透明度に戻す
        if (hitCircle != null)
        {
            var sr = hitCircle.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Color c = sr.color;
                c.a = originalAlpha;
                sr.color = c;
            }
        }

        isInvincible = false;
    }

    private void UpdateLifeUI()
    {
        for (int i = 0; i < lifeImages.Length; i++)
        {
            lifeImages[i].gameObject.SetActive(i < currentLife);
        }
    }

    public int GetLife()
    {
        return currentLife;
    }
}

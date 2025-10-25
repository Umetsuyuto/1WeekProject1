using UnityEngine;
using TMPro;

public class ReadyGoController : MonoBehaviour
{
    public TMP_Text readyText;
    public TMP_Text goText;
    public float readyDuration = 1.5f;
    public float goDuration = 1f;

    public EnemySpawner enemySpawner;

    void Start()
    {
        // ‰Šúó‘Ô‚Å–³Œø‰»
        enemySpawner.enabled = false;
        StartCoroutine(ReadyGoSequence());
    }

    System.Collections.IEnumerator ReadyGoSequence()
    {
        readyText.gameObject.SetActive(true);
        yield return new WaitForSeconds(readyDuration);
        readyText.gameObject.SetActive(false);

        goText.gameObject.SetActive(true);
        yield return new WaitForSeconds(goDuration);
        goText.gameObject.SetActive(false);

        // ƒQ[ƒ€ŠJn
        enemySpawner.enabled = true;
    }
}






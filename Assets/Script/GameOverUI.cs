using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("今回のスコア表示用TMP_Text")]
    public TMP_Text finalScoreText;

    void Start()
    {
        if (finalScoreText != null && ScoreManager.Instance != null)
        {
            finalScoreText.text = "" + ScoreManager.Instance.Score;
        }
        ScoreManager.Instance.ResetScore();
    }
}

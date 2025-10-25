using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    public int Score { get; private set; } = 0; // 撃破数

    private void Awake()
    {
        // シングルトン化 + シーン切り替えで破棄されない
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // 撃破数を増やす
    public void AddScore(int amount = 1)
    {
        Score += amount;
    }


    // スコアをリセットする場合
    public void ResetScore()
    {
        Score = 0;
    }
}

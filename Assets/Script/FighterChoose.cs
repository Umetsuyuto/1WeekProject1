using UnityEngine;

public class FighterChoose : MonoBehaviour
{
    public static FighterChoose Instance { get; private set; }

    public int ChooseID { get; private set; } = 0;//プレイヤー機の選択用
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
    public void SetId(int ids)
    {
        ChooseID = ids;
    }

  public void ResetChoose()//選択をリセット
    {
        ChooseID = 0;
    }
}

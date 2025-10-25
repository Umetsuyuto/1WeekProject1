using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChenger : MonoBehaviour
{
    [SerializeField] public string sceneName; // インスペクタから設定できるシーン名
    [SerializeField] private AudioSource seSource;
    private bool sounded=false;//SEが既に鳴ったか

    public void ChangeScene()
    {
        if (!string.IsNullOrEmpty(sceneName))
        {
            if (seSource != null&&sounded==false)
            {
                seSource.Play();
                Invoke(nameof(LoadScene), 1.0f); // SEが鳴り終わるまで待つ
                sounded = true;
                
            }
            else
            {
                LoadScene();
            }
        }
        else
        {
            Debug.LogWarning("シーン名が設定されてないよ！");
        }
    }
    private void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}

using UnityEngine;
using UnityEngine.InputSystem.HID;
using UnityEngine.SceneManagement;

public class ChooseButtons : MonoBehaviour
{
    [SerializeField] public string sceneNames; // インスペクタから設定できるシーン名
    [SerializeField] private AudioSource seSources;
    private bool soundeds = false;//SEが既に鳴ったか
    [SerializeField] private int ids;

    public void ChangeScenes()
    {
        if (!string.IsNullOrEmpty(sceneNames))
        {
            if (seSources != null && soundeds == false)
            {
                seSources.Play();
                Invoke(nameof(LoadScened), 1.0f); // SEが鳴り終わるまで待つ
                soundeds = true;

            }
            else
            {
                LoadScened();
            }
        }
        else
        {
            Debug.LogWarning("シーン名が設定されてないよ！");
        }
    }
    private void LoadScened()
    {
        if (FighterChoose.Instance)
        {
            FighterChoose.Instance.SetId(ids);
        }
        SceneManager.LoadScene(sceneNames);
    }
}
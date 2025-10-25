using UnityEngine;

public class Quit : MonoBehaviour
{
    public void QuitGame()
    {
        // ゲーム終了
        Application.Quit();

        // Unityエディタ上で動作確認するときはこれがないと止まらないからデバッグ用に書く
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

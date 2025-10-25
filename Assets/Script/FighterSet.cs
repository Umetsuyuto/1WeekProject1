using UnityEngine;

public class FighterSet : MonoBehaviour
{
    [SerializeField] private GameObject[] go;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (!FighterChoose.Instance || FighterChoose.Instance.ChooseID == 0)
        {
            go[0].SetActive(true);
        }
        else if (FighterChoose.Instance.ChooseID == 1)
        {
            go[1].SetActive(true);
        }
        else
        {
            go[2].SetActive(true);
        }
        FighterChoose.Instance.ResetChoose();
    }


}

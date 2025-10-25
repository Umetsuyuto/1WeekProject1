using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public AudioClip[] bgmClips;
    [SerializeField] private AudioSource audioSource;

    void Awake()
    {
 

        // ‚±‚±‚Åƒ‰ƒ“ƒ_ƒ€‘I‘ð
        PlayRandomBGM();
    }

    void PlayRandomBGM()
    {
        if (bgmClips.Length == 0) return;

        int index = Random.Range(0, bgmClips.Length);
        audioSource.clip = bgmClips[index];
        audioSource.Play();
    }
}

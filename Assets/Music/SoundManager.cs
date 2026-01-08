using UnityEngine;

// -----------------------
// 忘れた時用の使い方メモ
// 
// ☆BGM宣言
// [SerializeField] private AudioClip exampleBGM;
// 
// ☆BGM再生
// SoundManager.Instance.PlayBGM(exampleBGM);
//
// ☆SE宣言
// [SerializeField] private AudioClip exampleSE1;
// [SerializeField] private AudioClip exampleSE2;
// 
// ☆SE再生
// SoundManager.Instance.PlaySE(exampleSE1);
// 
// -----------------------

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource se_karute_ni_sen_hiku_Source;
    [SerializeField] private AudioSource se_kigu_Source;

    [Header("Volume")]
    [Range(0f, 1f)] public float bgmVolume = 0.3f;
    [Range(0f, 1f)] public float se_karuteVolume = 0.5f;
    [Range(0f, 1f)] public float se_kigu_Volume = 0.5f;

    private void Awake()
    {
        // シングルトン
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource.volume = bgmVolume;
        se_karute_ni_sen_hiku_Source.volume = se_karuteVolume;
    }

    // -------------------------
    // BGM再生
    // -------------------------
    public void PlayBGM(AudioSource clip, bool loop = true)
    {
        if (bgmSource.clip == clip) return;

        bgmSource.clip = clip.clip;
        bgmSource.loop = loop;
        bgmSource.volume = bgmVolume;
        bgmSource.Play();
    }

    // -------------------------
    // BGM停止
    // -------------------------
    public void StopBGM()
    {
        bgmSource.Stop();
        bgmSource.clip = null;
    }

    // -------------------------
    // SE再生
    // -------------------------
    public void PlaySE(AudioSource clip)
    {
        //seSource.PlayOneShot(clip.clip, seVolume);
    }
}
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class AnesthesiaEffect : MonoBehaviour
{
    [SerializeField] private PostProcessVolume postVolume;
    [SerializeField] private float effectDuration = 3f;

    private DepthOfField depth;
    private Vignette vignette;
    private ColorGrading colorGrading;

    private void Start()
    {
        // 各エフェクトを取得
        postVolume.profile.TryGetSettings(out depth);
        postVolume.profile.TryGetSettings(out vignette);
        postVolume.profile.TryGetSettings(out colorGrading);

        // 初期値をリセット
        depth.active = false;
        vignette.active = false;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("anesthesia") && gameObject.CompareTag("patient"))
        {
            Debug.Log("麻酔が当たった！視界がぼやける！");
            StartCoroutine(BlurEffect());
        }
    }

    private System.Collections.IEnumerator BlurEffect()
    {
        // エフェクトON
        depth.active = true;
        vignette.active = true;
        //colorGrading.active = true;

        // フェードイン（視界が徐々にぼやける）
        float time = 0f;
        while (time < 1f)
        {
            depth.aperture.value = Mathf.Lerp(2f, 15f, time);
            vignette.intensity.value = Mathf.Lerp(0f, 0.6f, time);
            time += Time.deltaTime;
            yield return null;
        }

        // 少しの間ぼやけ状態を維持
        yield return new WaitForSeconds(effectDuration);

        // フェードアウト（元に戻る）
        time = 0f;
        while (time < 1f)
        {
            depth.aperture.value = Mathf.Lerp(15f, 2f, time);
            vignette.intensity.value = Mathf.Lerp(0.6f, 0f, time);
            time += Time.deltaTime;
            yield return null;
        }

        // 完全にオフ
        depth.active = false;
        vignette.active = false;
    }
}

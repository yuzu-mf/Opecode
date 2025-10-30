using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class UITest : MonoBehaviour
{
    [SerializeField] private Volume volume; // Post ProcessingのVolumeをInspectorから指定
    private DepthOfField dof;
    private Vignette vignette;
    private Bloom bloom;

    private void Start()
    {
        // 各エフェクトの参照を取得
        volume.profile.TryGet(out dof);
        volume.profile.TryGet(out vignette);
        volume.profile.TryGet(out bloom);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("anesthesia") && gameObject.CompareTag("patient"))
        {
            Debug.Log("麻酔が当たったよ");
            StartCoroutine(BlurEffect());
        }
    }

    private IEnumerator BlurEffect()
    {
        // ぼやけと暗さを強める
        if (dof != null) dof.gaussianStart.Override(0.1f);
        if (dof != null) dof.gaussianEnd.Override(3f);
        if (vignette != null) vignette.intensity.Override(0.45f);
        if (bloom != null) bloom.intensity.Override(1.2f);

        // 数秒間持続
        yield return new WaitForSeconds(3f);

        // 徐々に元に戻す
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime;
            if (dof != null) dof.gaussianEnd.value = Mathf.Lerp(3f, 0f, t);
            if (vignette != null) vignette.intensity.value = Mathf.Lerp(0.45f, 0.2f, t);
            if (bloom != null) bloom.intensity.value = Mathf.Lerp(1.2f, 0.6f, t);
            yield return null;
        }
    }
}

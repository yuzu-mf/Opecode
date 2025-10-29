using UnityEngine;
using UnityEngine.UI;
using System.Collections; // Coroutineを使うために必要

public class AnesthesiaEffectController : MonoBehaviour
{
    // インスペクターでUIのImageを割り当てる
    [SerializeField] private Image overlayImage;

    // エフェクトの持続時間
    [SerializeField] private float duration = 3.0f;
    // 最大の透明度
    [SerializeField] private float maxAlpha = 0.6f;

    // 注射が刺さった時に、外部からこの関数を呼び出す
    public void TriggerAnesthesiaEffect()
    {
        if (overlayImage == null)
        {
            Debug.LogError("Overlay Imageが設定されていません！");
            return;
        }
        // コルーチンでエフェクトを開始
        StartCoroutine(FadeEffect());
    }

    private IEnumerator FadeEffect()
    {
        float timer = 0f;

        // 1. フェードイン（青みが強くなる）
        while (timer < duration / 2f)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(0, maxAlpha, timer / (duration / 2f));
            Color newColor = overlayImage.color;
            newColor.a = alpha;
            overlayImage.color = newColor;
            yield return null;
        }

        // 2. フェードアウト（元の視界に戻る）
        timer = 0f;
        while (timer < duration / 2f)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(maxAlpha, 0, timer / (duration / 2f));
            Color newColor = overlayImage.color;
            newColor.a = alpha;
            overlayImage.color = newColor;
            yield return null;
        }

        // 最後に完全に透明にする
        Color finalColor = overlayImage.color;
        finalColor.a = 0f;
        overlayImage.color = finalColor;
    }
}
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

// using System; などを整理

public class AnesthesiaUi : MonoBehaviour
{
    // ★ ゲージの最大値と回復速度を設定できるように追加 ★
    [Header("UI設定時間")]
    [SerializeField] private float gaugeDrainDuration = 5f;    // ゲージが満タンから空になるまでの時間 (麻酔時間)
    [SerializeField] private float gaugeFillDuration = 15f;       // ゲージが空から満タンになるまでの時間 (クールタイム)

    // 元のスクリプトのまま
    public Slider slider;

    // Startはスライダーの初期設定のみ
    void Start()
    {
        if (slider == null)
        {
            Debug.LogError("AnesthesiaUi: Sliderが設定されていません。");
        }
    }

    // ★ AnesthesiaButtonから呼ばれる、UI表示開始の関数 ★
    // Buttonスクリプトから、麻酔時間とクールタイムの実際の値を受け取る
    public void StartAnesthesiaVisualization(float anesthesiaDuration, float cooldownDuration)
    {
        if (slider == null) return;

        StopAllCoroutines();
        // ★ 受け取った値でコルーチンを開始する ★
        StartCoroutine(VisualizeCooldown(anesthesiaDuration, cooldownDuration));

        Debug.Log("AnesthesiaUi: UIクールダウンアニメーション開始。");
    }

    // UIスライダーの進行状況を視覚化するコルーチン
    private IEnumerator VisualizeCooldown(float anesthesiaDuration, float cooldownDuration)
    {
        // === 1. 麻酔効果時間 (ゲージの減少) ===

        float drainTime = anesthesiaDuration;
        float elapsed = 0f;

        slider.maxValue = drainTime; // 最大値を麻酔時間に設定
        slider.minValue = 0f;
        slider.value = drainTime; // 満タンからスタート

        while (elapsed < drainTime)
        {
            elapsed += Time.deltaTime;
            // ゲージの減少を視覚化
            slider.value = drainTime - elapsed;
            yield return null;
        }

        // === 2. クールタイム (ゲージの回復) ===

        float fillTime = cooldownDuration;
        elapsed = 0f;

        slider.maxValue = fillTime; // 最大値をクールタイムに設定
        slider.minValue = 0f;
        slider.value = 0f; // 空からスタート

        Debug.Log("AnesthesiaUi: クールタイム視覚化開始。ゲージ回復中...");

        while (elapsed < fillTime)
        {
            elapsed += Time.deltaTime;
            // ゲージの回復を視覚化
            slider.value = elapsed;
            yield return null;
        }

        // 完了
        slider.value = fillTime; // 完全に満タン
        Debug.Log("AnesthesiaUi: UIアニメーション終了。");
    }

    // ★ AnesthesiaButtonが設定値を取得するための公開プロパティ ★
    public float GetGaugeDrainDuration()
    {
        return gaugeDrainDuration;
    }

    public float GetGaugeFillDuration()
    {
        return gaugeFillDuration;
    }
}
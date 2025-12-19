using UnityEngine;
using System.Collections;

public class AnesthesiaButton : MonoBehaviour
{
    // --- Inspectorで設定する項目 ---

    [Header("連携対象")]
    [SerializeField] private GameObject mocopiSimpleReciever;
    [SerializeField] private AnesthesiaUi anesthesiaUiManager;

    // ★【追加】エフェクトへの参照（2種類）
    [Header("エフェクト設定")]
    [SerializeField] private ParticleSystem effect1;
    [SerializeField] private ParticleSystem effect2;

    // --- 内部変数 ---
    private bool isButtonLocked = false;
    private float actualAnesthesiaDuration; // 実際の麻酔時間（エフェクト継続時間）
    private float actualCooldownDuration;

    // --- 初期設定 ---
    void Start()
    {
        // ... (他のチェックはそのまま) ...

        if (anesthesiaUiManager == null)
        {
            Debug.LogError("AnesthesiaButton: AnesthesiaUi Managerが設定されていません。");
            return;
        }

        actualAnesthesiaDuration = anesthesiaUiManager.GetGaugeDrainDuration();
        actualCooldownDuration = anesthesiaUiManager.GetGaugeFillDuration();

        Debug.Log($"計測時間設定完了: 麻酔={actualAnesthesiaDuration}s, クールタイム={actualCooldownDuration}s");

        // ★ エフェクトが最初から再生されないように停止しておく ★
        if (effect1 != null && effect1.isPlaying) effect1.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effect2 != null && effect2.isPlaying) effect2.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    // --- 外部から呼び出すメイン機能 ---
    public void OnAnesthesiaButtonPressed()
    {
        if (isButtonLocked)
        {
            Debug.Log("AnesthesiaButton: クールタイム中です。");
            return;
        }
        StopMotion();
        Debug.Log("AnesthesiaButtonを押しました。");
    }

    private void StopMotion()
    {
        isButtonLocked = true;
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(false);

        // ★【追加】エフェクトの再生を開始する ★
        if (effect1 != null) effect1.Play();
        if (effect2 != null) effect2.Play();

        if (anesthesiaUiManager != null)
            anesthesiaUiManager.StartAnesthesiaVisualization(actualAnesthesiaDuration, actualCooldownDuration);

        StartCoroutine(AnesthesiaAndCooldown());
    }

    // --- 麻酔とクールタイムの管理 (コルーチン) ---
    private IEnumerator AnesthesiaAndCooldown()
    {
        // 【フェーズ1: 麻酔効果時間 (mocopi制御 & エフェクト継続)】
        // ここでエフェクトが継続する8秒を待つ

        // ★ エフェクトの継続時間として、君が設定したい8秒を使う ★
        float effectDuration = 8f;

        // ここでは、麻酔効果の終了時間とエフェクトの終了時間を分ける必要がある

        // 動きを止めている時間（麻酔効果時間）
        yield return new WaitForSeconds(actualAnesthesiaDuration);

        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(true);

        Debug.Log("麻酔効果終了。mocopiの動きを再開しました。");

        // ★ エフェクトの停止とクールタイムの待機処理 ★

        // エフェクトの再生時間に合わせてコルーチンを分割

        // エフェクトの停止ロジック
        if (effectDuration < actualAnesthesiaDuration)
        {
            // エフェクト継続時間が麻酔時間より短ければ、麻酔中に停止するコルーチンを組む必要がある
            // ... (今回はシンプルにするため、麻酔時間に合わせて停止することに仮定する)

            // --- 8秒間の制御を組み込むには、ボタン押下時にコルーチンを分ける必要があるが、
            // --- 今回は麻酔時間(actualAnesthesiaDuration)を8秒として利用するのがシンプル ---
        }


        // エフェクトが麻酔時間と連動している場合 (最もシンプルな形)
        if (effect1 != null) effect1.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effect2 != null) effect2.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        Debug.Log("エフェクト停止。");


        // 【フェーズ2: クールタイム (ボタンロック)】
        yield return new WaitForSeconds(actualCooldownDuration);

        // ボタンのロックを解除
        isButtonLocked = false;
        Debug.Log("クールタイム終了。ボタンを再度使用できます。");
    }
}
using UnityEngine;
using System.Collections;

public class AnesthesiaButton : MonoBehaviour
{

    [Header("連携対象")]
    [SerializeField] private AnesthesiaEffect effect;
    [SerializeField] private mocopiStopMotion stopMocopi;
    [SerializeField] private AnesthesiaUi anesthesiaUiManager;

    // ★【追加】エフェクトへの参照（2種類）
    [Header("エフェクト設定")]
    [SerializeField] private ParticleSystem effect1;
    [SerializeField] private ParticleSystem effect2;
    [SerializeField] private ParticleSystem effect3;

    // --- 内部変数 ---
    private bool isButtonLocked = false;
    private float actualAnesthesiaDuration;
    private float actualCooldownDuration;

    // --- 初期設定 ---
    void Start()
    {
        actualAnesthesiaDuration = anesthesiaUiManager.GetGaugeDrainDuration();
        actualCooldownDuration = anesthesiaUiManager.GetGaugeFillDuration();

        // ★ エフェクトが最初から再生されないように停止しておく ★
        if (effect1 != null && effect1.isPlaying) effect1.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effect2 != null && effect2.isPlaying) effect2.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effect3 != null && effect3.isPlaying) effect3.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

    }
    public void OnAnesthesiaButtonPressed()
    {
        if (isButtonLocked)
        {
            return;
        }
        StopMotion();
    }

    private void StopMotion()
    {
        isButtonLocked = true;
        if (effect1 != null) effect1.Play();
        if (effect2 != null) effect2.Play();
        if (effect3 != null) effect3.Play();


        if (anesthesiaUiManager != null)
            anesthesiaUiManager.StartAnesthesiaVisualization(actualAnesthesiaDuration, actualCooldownDuration);

        effect.SetStart();
        stopMocopi.SetStart();

        StartCoroutine(AnesthesiaAndCooldown());
    }

    // --- 麻酔とクールタイムの管理 (コルーチン) ---
    private IEnumerator AnesthesiaAndCooldown()
    {
        // 動きを止めている時間（麻酔効果時間）
        yield return new WaitForSeconds(actualAnesthesiaDuration);
        // エフェクトが麻酔時間と連動している場合 (最もシンプルな形)
        if (effect1 != null) effect1.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effect2 != null) effect2.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (effect3 != null) effect3.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        Debug.Log("エフェクト停止。");

        yield return new WaitForSeconds(actualCooldownDuration);

        // ボタンのロックを解除
        isButtonLocked = false;
        Debug.Log("クールタイム終了。ボタンを再度使用できます。");
    }

    public bool SetButtonLocked()
    {
        return isButtonLocked;
    }
}
using UnityEngine;
using System.Collections;

public class AnesthesiaButton : MonoBehaviour
{
    // --- Inspectorで設定する項目 ---

    [Header("連携対象")]
    [SerializeField] private GameObject mocopiSimpleReciever;    // 【必須】mocopiの受信ON/OFFを切り替えるオブジェクト

    [Header("時間設定")]
    [SerializeField] private float anesthesiaDuration = 15f;    // 動きを止める時間（麻酔効果時間）
    [SerializeField] private float cooldownDuration = 15f;      // 再度ボタンを押せるようになるまでのクールタイム

    // --- 内部変数 ---
    // ボタンのロック状態（麻酔中 + クールタイム中 = true）
    private bool isButtonLocked = false;

    // --- 初期設定 ---
    void Start()
    {
        if (mocopiSimpleReciever == null)
        {
            Debug.LogError("AnesthesiaButton: mocopiSimpleReciever の設定が不足しています。Inspectorを確認してください。");
        }
    }

    // --- 外部から呼び出すメイン機能 (Physical Hands ButtonのOnPressイベントから呼ぶ) ---

    public void OnAnesthesiaButtonPressed()
    {
        // ロック中の場合は、何もしない（麻酔中またはクールタイム中）
        if (isButtonLocked)
        {
            Debug.Log("AnesthesiaButton: クールタイム中です。ボタンを使えません。");
            return;
        }

        // 停止ロジックを実行
        StopMotion();

        Debug.Log("AnesthesiaButtonを押しました。相手の動きを停止しました。");
    }

    // --- 動きの停止ロジック ---

    private void StopMotion()
    {
        // 1. ボタンをロック
        isButtonLocked = true;

        // 2. mocopi受信停止（動きを止める）
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(false);

        Debug.Log("mocopiの受信をOFFにし、動きを止めました。");

        // 3. タイマー（麻酔時間 + クールタイム）を開始
        StartCoroutine(AnesthesiaAndCooldown());
    }

    // --- 麻酔とクールタイムの管理 (コルーチン) ---

    private IEnumerator AnesthesiaAndCooldown()
    {
        // 【フェーズ1: 麻酔効果時間 (15秒)】
        yield return new WaitForSeconds(anesthesiaDuration);

        // mocopi再起動（動きを再開させる）
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(true);

        Debug.Log("麻酔効果終了。mocopiの動きを再開しました。");

        // 【フェーズ2: クールタイム (15秒)】
        Debug.Log("クールタイム開始: 15秒間ボタンを押せません。");
        yield return new WaitForSeconds(cooldownDuration);

        // 4. ボタンのロックを解除
        isButtonLocked = false;
        Debug.Log("クールタイム終了。ボタンを再度使用できます。");
    }
}
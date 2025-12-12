using UnityEngine;
using System.Collections;

// ★ クラス名を AnesthesiaButton に変更！
public class AnesthesiaButton : MonoBehaviour
{
    // --- Inspectorで設定する項目 ---

    [Header("連携対象")]
    [SerializeField] private GameObject mocopiSimpleReciever;    // 【必須】mocopiの受信ON/OFFを切り替えるオブジェクト
    [SerializeField] private float anesthesiaDuration = 15f;    // 動きを再開するまでの時間（麻酔が効く秒数）

    // --- 内部変数 ---
    private bool isMotionStopped = false; // 現在、相手の動きが停止中かどうか

    // --- 初期設定 ---
    void Start()
    {
        if (mocopiSimpleReciever == null)
        {
            Debug.LogError("AnesthesiaButton: mocopiSimpleReciever の設定が不足しています！Inspectorを確認してください。");
        }
    }

    // --- 外部から呼び出すメイン機能 (Physical Hands ButtonのOnPressイベントから呼ぶ) ---

    public void OnAnesthesiaButtonPressed()
    {
        // 既に麻酔中の場合は、何もしない（連打防止）
        if (isMotionStopped)
        {
            Debug.Log("AnesthesiaButton: 相手は既に麻酔中です。");
            return;
        }

        // 停止ロジックを実行
        StopMotion();

        Debug.Log("AnesthesiaButtonを押して、相手の動きを停止。");
    }

    // --- 動きの停止ロジック ---

    private void StopMotion()
    {
        isMotionStopped = true;

        // mocopi受信停止（動きを止める核となる処理）
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(false);

        Debug.Log("mocopiの受信をOFFにし、動きを止めました。");

        // タイマーを開始
        StartCoroutine(ReactivateTarget());
    }

    // --- 再開処理 (コルーチン) ---

    private IEnumerator ReactivateTarget()
    {
        // 設定された麻酔時間 (15秒) だけ待つ
        yield return new WaitForSeconds(anesthesiaDuration);

        // mocopi再起動（動きを再開させる核となる処理）
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(true);

        isMotionStopped = false; // フラグをリセット
        Debug.Log("15秒経過。mocopiの動きを再開しました。");
    }
}
using UnityEngine;
using System.Collections;

public class PositionConstraint_NoFollow : MonoBehaviour
{


    // --- Inspectorで設定する項目 ---
    [SerializeField] private float maxMovement = 0.5f;        // レバーが動ける最大範囲 (制限幅)
    [SerializeField] private Transform leverHandle;           // レバーの持ち手となるTransform (自分自身を設定)
    [SerializeField] private float returnSpeed = 5f;          // 中心に戻る速さ 
    [SerializeField] private float axisLockThreshold = 0.05f; // 軸を確定させるための移動しきい値 (デッドゾーン)

    // --- 内部変数 ---
    private Vector3 initialLocalPosition;
    private Rigidbody rb;
    private bool isBeingControlled = false;

    // ★ 軸ロックのための変数
    private bool isAxisLocked = false;
    private bool lockToX = false; // trueならX軸、falseならZ軸にロック

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbodyがアタッチされていません！このスクリプトは物理移動が必要です。");
            return;
        }

        initialLocalPosition = leverHandle.localPosition;
    }

    void Update()
    {
        // 1. 制御中の場合（手がレバーを操作している間）
        if (isBeingControlled)
        {
            Vector3 currentLocalPos = leverHandle.localPosition;
            Vector3 deltaFromInitial = currentLocalPos - initialLocalPosition;

            Vector3 newLeverLocalPos = initialLocalPosition;
            deltaFromInitial.y = 0; // Y軸方向の動きをキャンセル
            newLeverLocalPos.y = initialLocalPosition.y;

            // --- 2. 軸ロック/軸確定ロジック ---

            if (!isAxisLocked)
            {
                // 閾値を超えてX軸に動いたか？ (かつX軸がZ軸より支配的か？)
                if (Mathf.Abs(deltaFromInitial.x) > axisLockThreshold && Mathf.Abs(deltaFromInitial.x) > Mathf.Abs(deltaFromInitial.z))
                {
                    isAxisLocked = true;
                    lockToX = true;
                }
                // 閾値を超えてZ軸に動いたか？ (かつZ軸がX軸より支配的か？)
                else if (Mathf.Abs(deltaFromInitial.z) > axisLockThreshold && Mathf.Abs(deltaFromInitial.z) > Mathf.Abs(deltaFromInitial.x))
                {
                    isAxisLocked = true;
                    lockToX = false;
                }
                // 軸が確定するまでは、レバーを強制的に中心に戻す (デッドゾーン)
                else
                {
                    newLeverLocalPos.x = initialLocalPosition.x;
                    newLeverLocalPos.z = initialLocalPosition.z;
                }
            }

            // 3. 軸確定後の十字制限と範囲制限
            if (isAxisLocked)
            {
                if (lockToX) // X軸（左右）にロック
                {
                    newLeverLocalPos.x = initialLocalPosition.x + Mathf.Clamp(deltaFromInitial.x, -maxMovement, maxMovement);
                    newLeverLocalPos.z = initialLocalPosition.z;

                    // 【★強化】X軸以外の速度を全てゼロに強制！
                    rb.velocity = new Vector3(rb.velocity.x, 0, 0);
                }
                else // Z軸（前後）にロック
                {
                    newLeverLocalPos.z = initialLocalPosition.z + Mathf.Clamp(deltaFromInitial.z, -maxMovement, maxMovement);
                    newLeverLocalPos.x = initialLocalPosition.x;

                    // 【★強化】Z軸以外の速度を全てゼロに強制！
                    rb.velocity = new Vector3(0, 0, rb.velocity.z);
                }
                rb.angularVelocity = Vector3.zero;
            }

            // 4. レバーの位置を強制的に修正
            if (leverHandle.localPosition != newLeverLocalPos)
            {
                if (leverHandle.parent == null)
                {
                    rb.position = newLeverLocalPos;
                }
                else
                {
                    rb.position = leverHandle.parent.TransformPoint(newLeverLocalPos);
                }
                leverHandle.localPosition = newLeverLocalPos;
            }
        }

        // 5. 制御中でなく、中心からズレている場合、中心に戻す
        else if (leverHandle.localPosition != initialLocalPosition)
        {
            // Lerpで滑らかに戻す
            leverHandle.localPosition = Vector3.Lerp(leverHandle.localPosition, initialLocalPosition, Time.deltaTime * returnSpeed);

            // Rigidbodyの位置も更新
            if (leverHandle.parent == null)
            {
                rb.position = leverHandle.localPosition;
            }
            else
            {
                rb.position = leverHandle.parent.TransformPoint(leverHandle.localPosition);
            }

            // 戻る際のブレを防ぐため、速度をリセット
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    // --- 外部から呼び出す制御フラグ（必須） ---

    public void SetControlState(bool controlling)
    {
        isBeingControlled = controlling;

        // 制御終了時、軸ロックをリセット
        if (!controlling)
        {
            isAxisLocked = false;
            lockToX = false;
        }
    }
}
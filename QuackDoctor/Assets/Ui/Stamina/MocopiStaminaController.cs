using Mocopi.Receiver;
using UnityEngine;
using UnityEngine.UI;

public class MocopiStaminaController : MonoBehaviour
{
    [Header("スタミナUIスライダー")]
    public Slider stamina;

    [Header("スタミナ減少速度（動いているときの減少量/秒）")]
    [SerializeField] private float decreaseSpeed = 0.2f;

    [Header("スタミナ回復速度（止まっているときの回復量/秒）")]
    [SerializeField] private float recoverySpeed = 0.1f;

    [Header("動作を検出するボーン（例: Hips や Chest）")]
    [SerializeField] private Transform motionReference;

    [Header("mocopiアバターのReciever")]
    [SerializeField] private MocopiSimpleReceiver mocopiSimpleReceiver;

    [Header("動いていると判定する最小移動距離")]
    [SerializeField] private float movementThreshold = 0.002f;

    private float currentStamina = 1f; // 0〜1範囲で管理
    private bool isExhausted = false;
    private Vector3 lastPosition;

    private void Start()
    {
        if (motionReference == null)
        {
            Debug.LogWarning("motionReference（動作判定用ボーン）が設定されていません。");
            enabled = false;
            return;
        }

        lastPosition = motionReference.position;

        if (stamina != null)
            stamina.value = currentStamina;
    }

    private void Update()
    {
        // mocopiアバターの動きを検出
        float movement = Vector3.Distance(motionReference.position, lastPosition);
        lastPosition = motionReference.position;

        bool isMoving = movement > movementThreshold;

        // ---- スタミナ計算 ----
        if (isMoving && !isExhausted)
        {
            // 動いている → 減少
            currentStamina -= 1;
            Debug.Log("動いてるよ！");
        }
        else
        {
            // 止まっている → 回復
            currentStamina += 1;
            Debug.Log("止まってるよ！");
        }

        // 範囲制限
        currentStamina = Mathf.Clamp01(currentStamina);

        if (stamina != null)
            stamina.value = currentStamina;

        // ---- スタミナ状態に応じた制御 ----
        if (!isExhausted && currentStamina <= 0f)
        {
            OnStaminaDepleted();
        }
        else if (isExhausted && currentStamina >= 0.3f)
        {
            OnStaminaRecovered();
        }
    }

    private void OnStaminaDepleted()
    {
        Debug.Log("スタミナ切れ：アバターの動作を停止します。");
        isExhausted = true;

        if (mocopiSimpleReceiver != null)
            mocopiSimpleReceiver.enabled = false;
    }

    private void OnStaminaRecovered()
    {
        Debug.Log("スタミナ回復：アバターの動作を再開しました。");
        isExhausted = false;

        if (mocopiSimpleReceiver != null)
            mocopiSimpleReceiver.enabled = true;
    }
}

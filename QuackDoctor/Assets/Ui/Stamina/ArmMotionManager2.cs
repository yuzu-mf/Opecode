using UnityEngine;
using UnityEngine.UI;

public class ArmMotionManager2 : MonoBehaviour
{
    [Header("腕のTransform（mocopiのボーン）")]
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;

    [Header("腕のCollider（当たり判定）")]
    [SerializeField] private Collider leftArmCollider;
    [SerializeField] private Collider rightArmCollider;

    [Header("UI要素")]
    [SerializeField] private Slider staminaSlider;

    [Header("設定パラメータ")]
    [SerializeField] private float decreaseSpeed = 3f;   // 減少スピード
    [SerializeField] private float increaseSpeed = 1.5f; // 回復スピード
    [SerializeField] private float motionThreshold = 5f; // 「動いている」とみなす角度差
    [SerializeField] private float checkInterval = 0.2f; // 判定間隔（秒）

    private Quaternion prevLeftRot;
    private Quaternion prevRightRot;
    private bool isMoving = false;

    private void Start()
    {
        if (leftArm == null || rightArm == null || staminaSlider == null)
        {
            Debug.LogError("ArmMotionManager: 参照が正しく設定されていません！");
            enabled = false;
            return;
        }

        prevLeftRot = leftArm.rotation;
        prevRightRot = rightArm.rotation;

        // 一定間隔で「腕が動いているか」をチェック
        InvokeRepeating(nameof(CheckArmMotion), 0f, checkInterval);
    }

    private void Update()
    {
        // 動いているかどうかで増減
        if (isMoving)
        {
            staminaSlider.value -= decreaseSpeed * Time.deltaTime;
        }
        else
        {
            staminaSlider.value += increaseSpeed * Time.deltaTime;
        }

        staminaSlider.value = Mathf.Clamp(staminaSlider.value, 0f, staminaSlider.maxValue);

        // スタミナが0ならColliderを無効化
        bool collidersEnabled = staminaSlider.value > 0f;
        SetCollidersEnabled(collidersEnabled);
    }

    // 一定間隔で呼ばれる処理
    private void CheckArmMotion()
    {
        bool leftMoving = IsArmMoving(leftArm, ref prevLeftRot);
        bool rightMoving = IsArmMoving(rightArm, ref prevRightRot);

        // どちらかが動いていれば true
        isMoving = leftMoving || rightMoving;
    }

    // 回転変化の比較
    private bool IsArmMoving(Transform arm, ref Quaternion previousRotation)
    {
        Quaternion delta = arm.rotation * Quaternion.Inverse(previousRotation);
        delta.ToAngleAxis(out float angle, out _);
        previousRotation = arm.rotation;

        return angle > motionThreshold;
    }

    private void SetCollidersEnabled(bool enabled)
    {
        if (leftArmCollider != null) leftArmCollider.enabled = enabled;
        if (rightArmCollider != null) rightArmCollider.enabled = enabled;
    }
}

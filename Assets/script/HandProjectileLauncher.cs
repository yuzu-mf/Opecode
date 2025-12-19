using UnityEngine;
using Mocopi.Receiver;

public class HandProjectileLauncher : MonoBehaviour
{
    public MocopiAvatar mocopiAvatar;
    public GameObject projectilePrefab;
    public float shootSpeed = 5.0f;
    public float maxDistance = 20.0f;
    public float angleThreshold = 30f;       // 腕が前にあると判定する角度
    public float resetAngleThreshold = 60f;  // 腕を戻したと判定する角度

    private GameObject activeProjectile = null;
    private Vector3 projectileStartPos;
    private bool hasFired = false;

    void Update()
    {
        if (mocopiAvatar == null) return;

        var leftHand = mocopiAvatar.LeftHandTransform;
        var rightHand = mocopiAvatar.RightHandTransform;
        var leftShoulder = mocopiAvatar.LeftShoulderTransform;
        var rightShoulder = mocopiAvatar.RightShoulderTransform;

        if (leftHand == null || rightHand == null || leftShoulder == null || rightShoulder == null) return;

        // 両腕のベクトル計算
        Vector3 leftArmDir = (leftHand.position - leftShoulder.position).normalized;
        Vector3 rightArmDir = (rightHand.position - rightShoulder.position).normalized;

        // アバターの向いている方向を使用（transform.forward → mocopiAvatarの向き）
        Vector3 avatarForward = mocopiAvatar.transform.forward;

        float leftAngle = Vector3.Angle(avatarForward, leftArmDir);
        float rightAngle = Vector3.Angle(avatarForward, rightArmDir);

        bool armsStretchedForward = leftAngle < angleThreshold && rightAngle < angleThreshold;
        bool armsLowered = leftAngle > resetAngleThreshold && rightAngle > resetAngleThreshold;

        if (armsStretchedForward && !hasFired && activeProjectile == null)
        {
            Vector3 spawnPos = (leftHand.position + rightHand.position) / 2f;

            activeProjectile = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(avatarForward));
            projectileStartPos = spawnPos;

            Rigidbody rb = activeProjectile.GetComponent<Rigidbody>();
            if (rb == null) rb = activeProjectile.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.velocity = avatarForward * shootSpeed;

            hasFired = true;
        }

        if (activeProjectile != null)
        {
            float dist = Vector3.Distance(projectileStartPos, activeProjectile.transform.position);
            if (dist > maxDistance)
            {
                Destroy(activeProjectile);
                activeProjectile = null;
            }
        }

        if (hasFired && armsLowered)
        {
            hasFired = false;
        }
    }
}

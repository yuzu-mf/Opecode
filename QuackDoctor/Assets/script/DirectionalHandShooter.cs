using UnityEngine;
using Mocopi.Receiver;

public class DirectionalHandShooter : MonoBehaviour
{
    public MocopiAvatar mocopiAvatar;
    public GameObject projectilePrefab;
    public float shootSpeed = 5f;
    public float triggerSpeed = 1.5f; // これ以上の速度で発射
    public float cooldown = 1f;

    private Vector3 previousHandPos;
    private bool initialized = false;
    private float lastShootTime = -999f;

    void Update()
    {
        if (mocopiAvatar == null || mocopiAvatar.RightHandTransform == null)
            return;

        Transform hand = mocopiAvatar.RightHandTransform;
        Vector3 currentPos = hand.position;

        if (!initialized)
        {
            previousHandPos = currentPos;
            initialized = true;
            return;
        }

        // 手の移動ベクトルと速度
        Vector3 velocity = (currentPos - previousHandPos) / Time.deltaTime;
        float speed = velocity.magnitude;

        // 下向きに速く動かしたときに発射（y方向マイナス＋一定速度）
        if (speed > triggerSpeed /*&& velocity.y < -0.5f */&& Time.time - lastShootTime > cooldown)
        {
            ShootProjectile(hand.position, velocity.normalized);
            lastShootTime = Time.time;
        }

        previousHandPos = currentPos;
    }

    void ShootProjectile(Vector3 origin, Vector3 direction)
    {
        GameObject projectile = Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb == null) rb = projectile.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.velocity = direction * shootSpeed;
    }
}

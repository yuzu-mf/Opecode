using UnityEngine;

public class ArmHitFlinger : MonoBehaviour
{
    [SerializeField] private float flingForce = 10f; // ”ò‚Î‚·‹­‚³

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;   // Rigidbody‚ª–³‚¢‚à‚Ì‚Í–³‹

        // ƒ‰ƒ“ƒ_ƒ€‚È•ûŒü‚ğ¶¬
        Vector3 randomDir = Random.onUnitSphere; // 360‹ƒ‰ƒ“ƒ_ƒ€•ûŒü

        // ã•ûŒü¬•ª‚ğ­‚µ‘«‚·‚Æ‚æ‚è”ò‚Ô
        randomDir += Vector3.up * 0.5f;
        randomDir.Normalize();

        // uŠÔ“I‚È—Í‚ğ‰Á‚¦‚é
        rb.AddForce(randomDir * flingForce, ForceMode.Impulse);
    }
}

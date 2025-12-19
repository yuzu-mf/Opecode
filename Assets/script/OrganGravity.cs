using UnityEngine;


public class OrganGravity : MonoBehaviour
{
    [SerializeField] private Transform centerPoint; // 中心点
    private Rigidbody rb;


    private const float radius = 0.5f;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
    }


    private void FixedUpdate()
    {
        if (centerPoint == null || rb == null) return;


        float distance = Vector3.Distance(transform.position, centerPoint.position);


        // 半径3より外なら重力を有効にする
        if (distance > radius)
        {
            rb.useGravity = true;
        }
    }
}
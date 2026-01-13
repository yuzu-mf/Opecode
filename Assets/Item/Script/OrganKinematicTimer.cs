using UnityEngine;

public class OrganKinematicTimer : MonoBehaviour
{
    private Rigidbody rb;
    private float spawnTime;
    private bool done = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        spawnTime = Time.time;
    }

    private void Update()
    {
        if (done) return;

        if (Time.time - spawnTime >= 4f)
        {
            if (rb != null)
            {
                rb.isKinematic = false;
            }

            done = true;
        }
    }
}
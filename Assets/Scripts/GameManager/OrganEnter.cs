using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrganEnter : MonoBehaviour
{
    private bool isObjectExit = false;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("opeSpot"))
        {
            rb.useGravity = true;
            isObjectExit = true;
        }
    }

    public bool IsObjectExit()
    {
        return isObjectExit;
    }
}

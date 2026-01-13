using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class OrganEnter : MonoBehaviour
{
    private OldTrigger old;
    private bool isObjectExit = false;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        old = GetComponent<OldTrigger>();
        rb.useGravity = false;
    }
    private void Update()
    {
        if (old != null && old.IsOldTrigger())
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

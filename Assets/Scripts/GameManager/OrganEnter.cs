using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrganEnter : MonoBehaviour
{
    [SerializeField] OldTrigger old;
    private bool isObjectExit = false;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
    }
    private void Update()
    {
        if (old.IsOldTrigger() == true)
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

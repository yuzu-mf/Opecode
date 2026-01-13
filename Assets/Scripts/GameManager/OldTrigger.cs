using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class OldTrigger : MonoBehaviour
{
    private bool isOldTrigger;
    private void Start()
    {
        isOldTrigger = false;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("organ"))
        {
            isOldTrigger = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("organ"))
        {
            isOldTrigger = true;
        }
    }

    public bool IsOldTrigger()
    {
        return isOldTrigger;
    }
}

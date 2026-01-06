using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SyringeEnter : MonoBehaviour
{
    private bool isObjectEnter = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("syringe"))
        {
            isObjectEnter = true;

            //Destroy(gameObject);
        }
    }

    public bool IsObjectEnter()
    {
        return isObjectEnter;
    }
}

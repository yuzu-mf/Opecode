using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewOrganEnter : MonoBehaviour
{
    private bool isObjectEnter = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NewOrgan"))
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

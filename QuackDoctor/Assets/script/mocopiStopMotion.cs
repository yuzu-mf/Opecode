using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mocopiStopMotion : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("anesthesia")&&gameObject.CompareTag("patient"))
        {
            targetObject.SetActive(false);
        }
    }
}

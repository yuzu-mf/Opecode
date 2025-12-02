using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestaaaaaaaScript : MonoBehaviour
{
    private bool isTouch=false;
    private void Update()
    {
        Debug.Log(isTouch);
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("patient"))
        {
            isTouch = false;
        }
        if (other.gameObject.CompareTag("houtai")&&isTouch==true)
        {
            Debug.Log("’u‚«Š·‚¦Š®—¹");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("patient"))
        {
            isTouch = true;
        }
    }

}

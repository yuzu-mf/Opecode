using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteObjectManager : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("mes"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("syringe"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("houtai"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("anesthesia"))
        {
            Destroy(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("NewOrgan"))
        {
            Destroy(collision.gameObject);
        }
    }
}

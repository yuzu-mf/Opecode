using UnityEngine;

public class HoutaiEnter : MonoBehaviour
{
    private bool isObjectEnter = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("houtai"))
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
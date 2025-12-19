using UnityEngine;

public class SkinDeleter : MonoBehaviour
{
    private bool isObjectEnter = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            isObjectEnter = true;

            Destroy(gameObject);
        }
    }

    public bool IsObjectEnter()
    {
        return isObjectEnter;
    }
}
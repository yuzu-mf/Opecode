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
    public bool ConsumeObjectEnter() // ƒCƒxƒ“ƒgÁ”ï
    {
        if (!isObjectEnter) return false;

        isObjectEnter = false;
        return true;
    }

    public bool IsObjectEnter()
    {
        return isObjectEnter;
    }
}
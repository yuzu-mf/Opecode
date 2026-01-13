using UnityEngine;

public class OpeSpotTrigger : MonoBehaviour
{
    private bool oldOrganExited = false;
    private bool newOrganEntered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NewOrgan"))
        {
            newOrganEntered = true;
        }
        else
        {
            newOrganEntered = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("organ"))
        {
            oldOrganExited = true;
        }
        else
        {
            oldOrganExited = false;
        }
    }

    public bool IsNewOrganEnter_ToOpeSpot()
    {
        return newOrganEntered;
    }

    public bool IsOrganExist_ToOpeSpot()
    {
        return oldOrganExited;
    }
}
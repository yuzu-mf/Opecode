using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonActive : MonoBehaviour
{
    public HandManager manager;
    public GameObject objectButton;
    // Update is called once per frame
    void Update()
    {
        if (manager.IsIndexExtended && !manager.IsMiddleExtended && !manager.IsPinkyExtended && !manager.IsRingExtended && !manager.IsThumbExtended)
        {
            objectButton.gameObject.SetActive(true);
        }
        else
        {
           objectButton .gameObject.SetActive(false);
        }
    }
}

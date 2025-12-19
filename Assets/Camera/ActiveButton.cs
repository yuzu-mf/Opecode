using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveButton : MonoBehaviour
{
    public HandManager handmanager;
    public GameObject button;
    public Transform handTransform;

    // Start is called before the first frame update
    void Start()
    {
        button.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(handmanager.IsIndexExtended &&
            !handmanager.IsMiddleExtended &&
            !handmanager.IsPinkyExtended &&
            !handmanager.IsRingExtended &&
            !handmanager.IsThumbExtended)
        {
            button.SetActive(true);
        }
        else
        {
            button.SetActive(false);
        }
    }
}

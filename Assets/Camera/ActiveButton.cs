using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveButton : MonoBehaviour
{
    public HandManager handmanager;
    [SerializeField] CameraButton camerabutton;
    public GameObject button;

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
            camerabutton.SetFinger(false);
        }
    }
}

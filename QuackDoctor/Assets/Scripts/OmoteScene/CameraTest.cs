using Leap;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraTest : MonoBehaviour
{
    public CameraButton button;
    public LeapServiceProvider provider;
    public HandManager handManager;

    public float rotateSpeed = 50f;

    void Update()
    {
        if (provider == null || provider.CurrentFrame == null) return;


        bool isMoving = false;

        if (button.OnLeft()==true)
        {
            //親指
            transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime, Space.World);
            isMoving = true;
        }
        else if (button.OnRight() == true)
        {
            //人差し指
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            isMoving = true;
        }

        if (!isMoving)
        {
            Vector3 currentRotation = transform.localEulerAngles;
            if (currentRotation.x > 180f)
                currentRotation.x -= 360f;

            float minX = -20f;
            float maxX = 40f;
            //下
            if (button.OnDown()==true && currentRotation.x < maxX)
            {
                transform.Rotate(Vector3.right, rotateSpeed * Time.deltaTime, Space.Self);
            }
            //上
            else if (button.OnUp()==true && currentRotation.x > minX)
            {
                transform.Rotate(Vector3.right, -rotateSpeed * Time.deltaTime, Space.Self);
            }
        }
    }
}

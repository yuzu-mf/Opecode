using Leap;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraTest : MonoBehaviour
{
    public CameraButton cButton;
    public LeapServiceProvider provider;
    public HandManager handManager;

    public float rotateSpeed = 50f;
    private bool isStop=false;

    void Update()
    {
        if (provider == null || provider.CurrentFrame == null) return;

        bool isMoving = false;

        Vector3 currentRotation = transform.localEulerAngles;
        if (currentRotation.x > 180f) currentRotation.x -= 360f;
        if (currentRotation.y > 180f) currentRotation.y -= 360f;

        if (cButton.OnLeft() == true&&isStop==true)
        {
            //親指
            transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime, Space.World);
            isMoving = true;
        }
        else if (cButton.OnRight() == true && isStop == true)
        {
            //人差し指
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            isMoving = true;
        }

        if (!isMoving && isStop == true)
        {
            float minX = -5f;
            float maxX = 40f;
            //下
            if (cButton.OnDown() == true && currentRotation.x < maxX)
            {
                transform.Rotate(Vector3.right, rotateSpeed * Time.deltaTime, Space.Self);
            }
            //上
            else if (cButton.OnUp()== true && currentRotation.x > minX)
            {
                transform.Rotate(Vector3.right, -rotateSpeed * Time.deltaTime, Space.Self);
            }
        }

        if (!handManager.IsFullOpen)
        {
            isStop = true;
        }
        else
        {
            isStop= false;
        }
    }
}

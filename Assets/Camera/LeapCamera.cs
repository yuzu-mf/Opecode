using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class LeapCamera : MonoBehaviour
{
    public LeapServiceProvider provider;
    public HandManager handManager;

    public float rotateSpeed = 50f;

    void Update()
    {
        if (provider == null || provider.CurrentFrame == null) return;
            Vector3 currentRotation = transform.localEulerAngles;
            if (currentRotation.x > 180f) currentRotation.x -= 360f;
            if (currentRotation.y > 180f) currentRotation.y -= 360f;
             float minY = 30f;
             float maxY = 20f;


             bool isMoving = false;

            if (handManager.IsIndexExtended && !handManager.IsMiddleExtended &&
            !handManager.IsPinkyExtended && !handManager.IsRingExtended &&
            !handManager.IsThumbExtended &&currentRotation.y > minY)
            {
                //親指
            transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime, Space.World);
                isMoving = true;
            }
            else if (!handManager.IsIndexExtended && !handManager.IsMiddleExtended &&
            !handManager.IsPinkyExtended && !handManager.IsRingExtended &&
            handManager.IsThumbExtended&&currentRotation.y < maxY)
            {
             //人差し指
                transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
                isMoving = true;
            }

            if (!isMoving)
            {
                float minX = -20f; 
                float maxX = 40f; 
                 //人差し指＆中指
                if (handManager.IsIndexExtended && handManager.IsMiddleExtended && !handManager.IsPinkyExtended && !handManager.IsRingExtended && !handManager.IsThumbExtended && currentRotation.x < maxX)
                {
                    transform.Rotate(Vector3.right, rotateSpeed * Time.deltaTime, Space.Self);
                }
                //人差し指＆中指＆親指
                else if (handManager.IsIndexExtended && handManager.IsMiddleExtended && !handManager.IsPinkyExtended && !handManager.IsRingExtended && handManager.IsThumbExtended && currentRotation.x > minX)
                {
                    transform.Rotate(Vector3.right, -rotateSpeed * Time.deltaTime, Space.Self);
                }
            }
    }
}
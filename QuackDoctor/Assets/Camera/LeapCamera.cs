using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class LeapCamera : MonoBehaviour
{
    public LeapServiceProvider provider;

    public float rotateSpeed = 50f;
    public float edgeSizeX = 10f;
    public float edgeSizeY = 10f;

   

    void Update()
    {
        if (provider == null || provider.CurrentFrame == null) return;

        var hands = provider.CurrentFrame.Hands;
        foreach (var hand in hands)
        {
            Vector3 handScreenPos = Camera.main.WorldToScreenPoint(hand.Pinky.TipPosition);

            bool isMoving = false;

            if (handScreenPos.x <= edgeSizeX)
            {
                transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime, Space.World);
                isMoving = true;
            }
            else if (handScreenPos.x >= Screen.width - edgeSizeX)
            {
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

                if (handScreenPos.y <= edgeSizeY && currentRotation.x < maxX)
                {
                    transform.Rotate(Vector3.right, rotateSpeed * Time.deltaTime, Space.Self);
                }
                else if (handScreenPos.y >= Screen.height - edgeSizeY && currentRotation.x > minX)
                {
                    transform.Rotate(Vector3.right, -rotateSpeed * Time.deltaTime, Space.Self);
                }
            }
        }
    }
}
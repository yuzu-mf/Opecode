using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class LeapCamera : MonoBehaviour
{
    public LeapServiceProvider provider;

    public float rotateSpeed = 50f; // 回転速度
    public float edgeSizeX = 10f;    // 端と判定する幅（px）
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
                if (handScreenPos.y <= edgeSizeY)
                {
                    transform.Rotate(Vector3.right, rotateSpeed * Time.deltaTime, Space.Self);
                }
                else if (handScreenPos.y >= Screen.height - edgeSizeY)
                {
                    transform.Rotate(Vector3.right, -rotateSpeed * Time.deltaTime, Space.Self);
                }
            }
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

public class LeapCamera : MonoBehaviour
{
    public LeapServiceProvider provider;

    public float rotateSpeed = 50f; // 回転速度
    public float edgeSize = 10f;    // 端と判定する幅（px）

    void Update()
    {
        if (provider == null || provider.CurrentFrame == null) return;

        // 検出中の手を取得
        var hands = provider.CurrentFrame.Hands;
        foreach (var hand in hands)
        {
            // 手のワールド座標をスクリーン座標に変換
            Vector3 handScreenPos = Camera.main.WorldToScreenPoint(hand.Pinky.TipPosition);

            if (handScreenPos.x <= edgeSize)
            {
                transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime);
            }
            else if (handScreenPos.x >= Screen.width - edgeSize)
            {
                transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
            }
            else if (handScreenPos.y >= Screen.height - edgeSize)
            {
                transform.Rotate(Vector3.right, -rotateSpeed * Time.deltaTime);
            }
            else if (handScreenPos.y <= edgeSize)
            {
                transform.Rotate(Vector3.right, rotateSpeed * Time.deltaTime);
            }
        }
    }
}
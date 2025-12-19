using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;
public class HandMirror : MonoBehaviour
{
    [Header("Leap Provider")]
    public LeapServiceProvider provider; // Inspector で設定可能

    [Header("Target Hand Object")]
    public GameObject targetHandObject;  // 追従させたい別手オブジェクト

    [Header("Settings")]
    public bool useLeftHand = true;      // 左手か右手か
    public float followSpeed = 10f;      // 追従速度

    void Start()
    {
        if (provider == null)
        {
            provider = FindObjectOfType<LeapServiceProvider>();
        }
    }

    void Update()
    {
        if (provider == null || provider.CurrentFrame == null || targetHandObject == null) return;

        Hand handToUse = null;

        // 左右の操作手を取得
        foreach (var hand in provider.CurrentFrame.Hands)
        {
            if (useLeftHand && hand.IsLeft) handToUse = hand;
            if (!useLeftHand && hand.IsRight) handToUse = hand;
        }

        if (handToUse != null)
        {
            // 手の位置を別オブジェクトに反映
            Vector3 handPos = new Vector3(
                handToUse.PalmPosition.x,
                handToUse.PalmPosition.y,
                handToUse.PalmPosition.z
            );
            targetHandObject.transform.position = Vector3.Lerp(
                targetHandObject.transform.position,
                handPos,
                Time.deltaTime * followSpeed
            );

            // 手の回転を Basis から Quaternion に変換して反映
            var basis = handToUse.Basis;
            Matrix4x4 m = new Matrix4x4();
            m.SetColumn(0, new Vector4(basis.xBasis.x, basis.xBasis.y, basis.xBasis.z, 0));
            m.SetColumn(1, new Vector4(basis.yBasis.x, basis.yBasis.y, basis.yBasis.z, 0));
            m.SetColumn(2, new Vector4(basis.zBasis.x, basis.zBasis.y, basis.zBasis.z, 0));
            m.SetColumn(3, new Vector4(0, 0, 0, 1));

            Quaternion handRot = Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));

            targetHandObject.transform.rotation = Quaternion.Slerp(
                targetHandObject.transform.rotation,
                handRot,
                Time.deltaTime * followSpeed
            );
        }
    }
}
using Fusion;
using UnityEngine;

public class LeapSync : NetworkBehaviour
{
    [Networked] public Quaternion LeftHandRot { get; set; }
    [Networked] public Quaternion RightHandRot { get; set; }

    public Transform leftHand;
    public Transform rightHand;

    public override void FixedUpdateNetwork()
    {
        if (Object.HasInputAuthority)
        {
            // 自分の動きを送信
            if (leftHand != null) LeftHandRot = leftHand.localRotation;
            if (rightHand != null) RightHandRot = rightHand.localRotation;
        }
        else
        {
            // 相手の動きを受信して適用
            if (leftHand != null) leftHand.localRotation = LeftHandRot;
            if (rightHand != null) rightHand.localRotation = RightHandRot;
        }
    }
}
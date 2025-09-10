using Fusion;
using UnityEngine;

public class MocopiSync : NetworkBehaviour
{
    [Networked] public Quaternion HeadRot { get; set; }
    [Networked] public Quaternion LeftHandRot { get; set; }
    [Networked] public Quaternion RightHandRot { get; set; }

    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    public override void FixedUpdateNetwork()
    {
        if (Object.HasInputAuthority)
        {
            // 自分 → データ送信
            HeadRot = head.localRotation;
            LeftHandRot = leftHand.localRotation;
            RightHandRot = rightHand.localRotation;
        }
        else
        {
            // 相手 → データ反映
            head.localRotation = HeadRot;
            leftHand.localRotation = LeftHandRot;
            rightHand.localRotation = RightHandRot;
        }
    }
}
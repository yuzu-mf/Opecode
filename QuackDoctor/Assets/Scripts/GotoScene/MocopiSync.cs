using Fusion;
using UnityEngine;

public class MocopiSync : NetworkBehaviour
{
    // --- Networked プロパティとして Quaternion を定義 ---
    [Networked] public Quaternion HeadRot { get; set; }
    [Networked] public Quaternion LeftHandRot { get; set; }
    [Networked] public Quaternion RightHandRot { get; set; }
    [Networked] public Quaternion HipsRot { get; set; }

    // --- mocopi のアバターのボーン参照 ---
    [SerializeField] private Transform head;
    [SerializeField] private Transform leftHand;
    [SerializeField] private Transform rightHand;
    [SerializeField] private Transform hips;

    public override void FixedUpdateNetwork()
    {
        if (Object.HasInputAuthority)
        {
            // mocopi を持っている本人 → mocopi の値を送信
            HeadRot = head.localRotation;
            LeftHandRot = leftHand.localRotation;
            RightHandRot = rightHand.localRotation;
            HipsRot = hips.localRotation;
        }
        else
        {
            // 他プレイヤー → ネットワークから受け取った回転を適用
            head.localRotation = HeadRot;
            leftHand.localRotation = LeftHandRot;
            rightHand.localRotation = RightHandRot;
            hips.localRotation = HipsRot;
        }
    }
}

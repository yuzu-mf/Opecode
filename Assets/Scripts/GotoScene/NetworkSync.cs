using Fusion;
using UnityEngine;

/// <summary>
/// 汎用のボーン同期コンポーネント（Mocopi / LeapMotion 共通）
/// </summary>
public class NetworkSync : NetworkBehaviour
{
    // ---- 同期したいボーンを設定 ----
    [Header("Target Bones")]
    public Transform head;
    public Transform leftHand;
    public Transform rightHand;

    // ---- ネットワーク同期変数 ----
    [Networked] private Vector3 HeadPos { get; set; }
    [Networked] private Quaternion HeadRot { get; set; }

    [Networked] private Vector3 LeftHandPos { get; set; }
    [Networked] private Quaternion LeftHandRot { get; set; }

    [Networked] private Vector3 RightHandPos { get; set; }
    [Networked] private Quaternion RightHandRot { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (Object.HasInputAuthority)
        {
            // 自分 → データ送信
            if (head != null)
            {
                HeadPos = head.position;
                HeadRot = head.rotation;
            }
            if (leftHand != null)
            {
                LeftHandPos = leftHand.position;
                LeftHandRot = leftHand.rotation;
            }
            if (rightHand != null)
            {
                RightHandPos = rightHand.position;
                RightHandRot = rightHand.rotation;
            }
        }
        else
        {
            // 相手 → データ受信して反映
            if (head != null)
                head.SetPositionAndRotation(HeadPos, HeadRot);
            if (leftHand != null)
                leftHand.SetPositionAndRotation(LeftHandPos, LeftHandRot);
            if (rightHand != null)
                rightHand.SetPositionAndRotation(RightHandPos, RightHandRot);
        }
    }
}
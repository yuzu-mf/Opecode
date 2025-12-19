using UnityEngine;
using Fusion;
using Leap;

public class NetworkedLeapHand : NetworkBehaviour
{
    [Header("Leap Motion Controller")]
    public Controller leapController;

    [Header("トレースする手")]
    public Transform targetHand;

    [Header("コピーする手の種類")]
    public bool copyLeftHand = true;

    // ローカルで計算した手の位置・回転
    [Networked]
    private Vector3 netPosition { get; set; }

    [Networked]
    private Quaternion netRotation { get; set; }

    void Update()
    {
        if (!Object.HasInputAuthority) return; // 自分の手だけ処理

        if (leapController == null || targetHand == null) return;

        Frame frame = leapController.Frame();
        Hand hand = null;

        foreach (Hand h in frame.Hands)
        {
            if (copyLeftHand && h.IsLeft) { hand = h; break; }
            if (!copyLeftHand && h.IsRight) { hand = h; break; }
        }

        if (hand == null) return;

        // 手の平の位置
        Vector3 palmPos = new Vector3(hand.PalmPosition.x, hand.PalmPosition.y, hand.PalmPosition.z) * 0.001f;
        Quaternion palmRot = Quaternion.LookRotation(
            new Vector3(hand.Direction.x, hand.Direction.y, hand.Direction.z),
            new Vector3(hand.PalmNormal.x, hand.PalmNormal.y, hand.PalmNormal.z)
        );

        // Networked State に書き込み
        netPosition = palmPos;
        netRotation = palmRot;

        // ローカル表示
        targetHand.position = palmPos;
        targetHand.rotation = palmRot;
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasInputAuthority)
        {
            // リモート側はネットワークの値でトレース
            targetHand.position = Vector3.Lerp(targetHand.position, netPosition, 0.5f);
            targetHand.rotation = Quaternion.Slerp(targetHand.rotation, netRotation, 0.5f);
        }
    }
}
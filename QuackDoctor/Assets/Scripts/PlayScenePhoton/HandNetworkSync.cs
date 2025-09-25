using Fusion;
using UnityEngine;
using Leap.HandsModule; // HandBinder の名前空間

public class HandNetworkSync : NetworkBehaviour
{
    [SerializeField] private HandBinder handBinder;

    [Networked] private Vector3 wristPos { get; set; }
    [Networked] private Quaternion wristRot { get; set; }
    [Networked] private bool IsGrabbing { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (handBinder == null) return;

        if (Object.HasInputAuthority)
        {
            var leapHand = handBinder.LeapHand;
            if (leapHand != null)
            {
                wristPos = leapHand.WristPosition;
                wristRot = leapHand.Rotation;
                IsGrabbing = leapHand.GrabStrength > 0.8f;
            }
        }
        else
        {
            // リモート側は補間して滑らかに表示
            handBinder.transform.position = Vector3.Lerp(handBinder.transform.position, wristPos, 0.5f);
            handBinder.transform.rotation = Quaternion.Slerp(handBinder.transform.rotation, wristRot, 0.5f);

            // 掴みビジュアルなどを反映
            ApplyGrabVisual(IsGrabbing);
        }
    }

    void ApplyGrabVisual(bool grabbing)
    {
        // マテリアル色で掴みを表す
        var rend = handBinder.GetComponentInChildren<Renderer>();
        if (rend != null) rend.material.color = grabbing ? Color.red : Color.white;
    }
}
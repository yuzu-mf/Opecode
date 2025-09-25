using Fusion;
using UnityEngine;

public class RemoteHandVisualizer : NetworkBehaviour
{
    [Networked] public Vector3 wristPos { get; private set; }
    [Networked] public Quaternion wristRot { get; private set; }
    [Networked] public bool isGrabbing { get; private set; }

    void Update()
    {
        // ネットワーク同期を反映
        transform.position = wristPos;
        transform.rotation = wristRot;

        // オプション：掴み状態で色を変える
        GetComponent<Renderer>().material.color = isGrabbing ? Color.red : Color.white;
    }
}
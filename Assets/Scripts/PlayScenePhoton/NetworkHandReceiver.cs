using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class NetworkHandReceiver : NetworkBehaviour
{
    [SerializeField] private Transform wristRoot;
    private Dictionary<int, Transform> boneDict = new Dictionary<int, Transform>();

    public override void Spawned()
    {
        RegisterBones(wristRoot);
    }

    void RegisterBones(Transform root)
    {
        boneDict[root.GetInstanceID()] = root;
        foreach (Transform child in root)
        {
            RegisterBones(child);
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All, InvokeLocal = false)]
    public void RPC_ApplyBone(int id, Vector3 pos, Quaternion rot)
    {
        if (boneDict.TryGetValue(id, out var bone))
        {
            bone.localPosition = pos;
            bone.localRotation = rot;
        }
    }
}
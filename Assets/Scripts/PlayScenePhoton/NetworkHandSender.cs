using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class NetworkHandSender : NetworkBehaviour
{
    [SerializeField] private Transform wristRoot; // Wrist ÇÃ Transform
    private List<Transform> boneTransforms = new List<Transform>();

    public override void Spawned()
    {
        // éwÇ‚éËéÒÇ»Ç«ÅAìØä˙ëŒè€ÇÃ Transform Çìoò^
        CollectBoneTransforms(wristRoot);
    }

    void CollectBoneTransforms(Transform root)
    {
        boneTransforms.Add(root);
        foreach (Transform child in root)
        {
            CollectBoneTransforms(child);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (Object.HasStateAuthority)
        {
            foreach (var bone in boneTransforms)
            {
                RPC_SendBone(bone.GetInstanceID(), bone.localPosition, bone.localRotation);
            }
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All, InvokeLocal = false)]
    private void RPC_SendBone(int id, Vector3 pos, Quaternion rot)
    {
        var target = FindBoneById(id);
        if (target != null)
        {
            target.localPosition = pos;
            target.localRotation = rot;
        }
    }

    private Transform FindBoneById(int id)
    {
        foreach (var bone in boneTransforms)
        {
            if (bone.GetInstanceID() == id)
                return bone;
        }
        return null;
    }
}
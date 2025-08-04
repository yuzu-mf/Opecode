using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempNetPlayer : NetworkBehaviour
{
    public override void Spawned()
    {
        if (Object.HasInputAuthority)
        {
            Debug.Log("This is the local player");
        }
    }
}
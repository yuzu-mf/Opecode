using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestTrigger : MonoBehaviour
{
    private Collider objectCollider;

    // Start is called before the first frame update
    void Start()
    {
        objectCollider = GetComponent<Collider>();

        objectCollider.isTrigger = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanvasMove : MonoBehaviour
{
    private float amplitude = 0.05f; 
    private float speed = 2f;       

    private Vector3 startPos;
    void Start()
    {
        startPos = transform.position; 
    }
    void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * amplitude;
        transform.position = startPos + new Vector3(0, y, 0);
    }
}

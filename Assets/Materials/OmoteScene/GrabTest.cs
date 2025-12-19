using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabTest : MonoBehaviour
{
    public HandManager handManager;    // あなたが使っている HandManager
    public bool IsGrabbed { get; private set; }

    private int touchingHands = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))  // 手オブジェクトに "Hand" をつけておく
        {
            touchingHands++;
            Debug.Log("掴んでる");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            touchingHands--;
        }
    }

    void Update()
    {
        // 触っていて & 手を閉じている瞬間だけ「掴んでいる」
        IsGrabbed = touchingHands > 0 && handManager.IsFullClose;
    }
}


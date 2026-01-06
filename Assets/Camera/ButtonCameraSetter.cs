using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonCameraSetter : MonoBehaviour
{
    [SerializeField] Camera mainCamera;       // メイン
    [SerializeField] Camera buttonCamera;     // ボタンのカメラ
    [SerializeField] Transform button;        // 見る対象
    [SerializeField] LayerMask blockMask;     // 机・壁のLayer

    void Update()
    {
        Vector3 dir = button.position - mainCamera.transform.position;
        float dist = dir.magnitude;

        bool isBlocked = Physics.Raycast(
            mainCamera.transform.position,
            dir.normalized,
            dist,
            blockMask
        );

        buttonCamera.enabled = isBlocked;
    }
}
using UnityEngine;
using Mocopi.Receiver;

public class HandBallCreator : MonoBehaviour
{
    public MocopiAvatar mocopiAvatar; // mocopiアバターへの参照
    public GameObject ballPrefab;     // 表示する球体のPrefab（Inspectorでアサイン）
    private GameObject currentBall;   // 生成した球体のインスタンス

    void Start()
    {
        if (ballPrefab != null)
        {
            currentBall = Instantiate(ballPrefab);
        }
        else
        {
            // ballPrefabが指定されていない場合、Unity標準の球体を作成
            currentBall = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        }

        currentBall.transform.localScale = Vector3.one * 0.1f; // サイズ調整
    }

    void Update()
    {
        if (mocopiAvatar == null || currentBall == null) return;

        var leftHand = mocopiAvatar.LeftHandTransform;
        var rightHand = mocopiAvatar.RightHandTransform;
        Vector3 lefthandPos = leftHand.position;
        Vector3 righthandPos= rightHand.position;

        if (leftHand != null && rightHand != null)
        {
            // 左手と右手の中間点を計算
            Vector3 middlePos = (leftHand.position + rightHand.position) / 2f;
            float distance = Vector3.Distance(lefthandPos, righthandPos);
            // 球体をその位置に移動
            currentBall.transform.position = middlePos;
            currentBall.transform.localScale=new Vector3(distance, distance, distance);
            
        }
    }
}

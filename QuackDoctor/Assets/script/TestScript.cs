using UnityEngine;
using Mocopi.Receiver; // MocopiAvatarが属している名前空間

public class TestScript : MonoBehaviour
{
    public MocopiAvatar mocopiAvatar;

    void Update()
    {
        if (mocopiAvatar == null) return;

        Transform leftArm = mocopiAvatar.LeftUpperArmTransform;

        if (leftArm != null)
        {
            float angleX = leftArm.localEulerAngles.x;

            //Debug.Log(angleX);
            // 単純な例：腕がある角度以上上がったらログを出す
            if (angleX < 360f && angleX > 300f)
            {
                Debug.Log(angleX);
            }
        }
    }
}

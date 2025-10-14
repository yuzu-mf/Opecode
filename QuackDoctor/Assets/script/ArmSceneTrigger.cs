using UnityEngine;
using UnityEngine.SceneManagement;

public class ArmSceneTrigger : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Play2Scene";

    private static bool rightArmHit = false;
    private static bool leftArmHit = false;
    private static bool hasLoaded = false; // 二重遷移防止

    private void OnTriggerEnter(Collider other)
    {
        // 右腕が右ターゲットに当たった
        if (other.CompareTag("RightArm") && gameObject.CompareTag("RightTarget"))
        {
            rightArmHit = true;
            Debug.Log("右腕がターゲットに当たりました！");
        }

        // 左腕が左ターゲットに当たった
        if (other.CompareTag("LeftArm") && gameObject.CompareTag("LeftTarget"))
        {
            leftArmHit = true;
            Debug.Log("左腕がターゲットに当たりました！");
        }

        // 両方が当たったら一度だけシーン遷移
        if (rightArmHit && leftArmHit && !hasLoaded)
        {
            hasLoaded = true;
            Debug.Log("両腕が一度ずつ当たったのでシーン遷移します！");
            SceneManager.LoadScene(nextSceneName);
        }
    }
}


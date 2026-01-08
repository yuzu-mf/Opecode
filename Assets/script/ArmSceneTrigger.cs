using UnityEngine;
using UnityEngine.SceneManagement;

public class ArmSceneTrigger : MonoBehaviour
{
    private bool isActive = false;

    private void OnTriggerEnter(Collider other)
    {
        // 右腕が右ターゲットに当たった
        if (other.CompareTag("RightArm") && gameObject.CompareTag("RightTarget"))
        {
            isActive = true;
            Debug.Log("右腕がターゲットに当たりました！");
        }
    }
    public bool GetIsActive()
    {
        Debug.Log("Trueになったよ！");
        return isActive;
    }
    public void  SetIsActive(bool isAct)
    {
        isActive = isAct;
    }
}


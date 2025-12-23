using System.Collections;
using UnityEngine;

public class mocopiStopMotion : MonoBehaviour
{
    [SerializeField] private GameObject mocopiSimpleReciever;
    [SerializeField] private float reactivateDelay = 8f; 

    [Header("腕のCollider（当たり判定）")]
    [SerializeField] private Collider leftArmCollider;
    [SerializeField] private Collider rightArmCollider;

    public void SetStart()
    {
        Debug.Log("anesthesia と patient が接触しました。");

        // mocopi受信停止
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(false);

        // 腕の当たり判定を無効化
        SetArmCollidersEnabled(false);
        Debug.Log("当たり判定を無効化しました");

        // 数秒後に再アクティブ化
        StartCoroutine(ReactivateTarget());

    }
    private IEnumerator ReactivateTarget()

    {
        yield return new WaitForSeconds(reactivateDelay);

        // mocopi再起動
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(true);

        // 腕の当たり判定を再有効化
        SetArmCollidersEnabled(true);
    }

    private void SetArmCollidersEnabled(bool enabled)
    {
        if (leftArmCollider != null)
            leftArmCollider.enabled = enabled;
        if (rightArmCollider != null)
            rightArmCollider.enabled = enabled;
    }
}

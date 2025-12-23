using System.Collections;
using UnityEngine;

public class mocopiStopMotion : MonoBehaviour
{
<<<<<<< HEAD

    [SerializeField] private GameObject mocopiSimpleReciever;
    [SerializeField] private float reactivateDelay = 8f; 
=======
    [SerializeField] private GameObject mocopiSimpleReciever;
    [SerializeField] private float reactivateDelay = 3f; // 数秒後に復活（時間はInspectorで変更可）
>>>>>>> Cshow

    [Header("腕のCollider（当たり判定）")]
    [SerializeField] private Collider leftArmCollider;
    [SerializeField] private Collider rightArmCollider;

<<<<<<< HEAD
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
=======
    private void OnCollisionEnter(Collision other)
    {
        // anesthesia（麻酔）と patient（自分）がぶつかった場合
        if (other.gameObject.CompareTag("anesthesia") && gameObject.CompareTag("patient"))
        {
            Debug.Log("anesthesia と patient が接触しました。");

            // mocopi受信停止
            if (mocopiSimpleReciever != null)
                mocopiSimpleReciever.SetActive(false);

            // anesthesia のColliderを無効化（再接触防止）
            if (other.gameObject.TryGetComponent(out Collider anesthesiaCollider))
                anesthesiaCollider.enabled = false;

            // 腕の当たり判定を無効化
            SetArmCollidersEnabled(false);
            Debug.Log("当たり判定を無効化しました");

            // 数秒後に再アクティブ化
            StartCoroutine(ReactivateTarget(other.gameObject));
        }
    }

    private IEnumerator ReactivateTarget(GameObject target)
>>>>>>> Cshow
    {
        yield return new WaitForSeconds(reactivateDelay);

        // mocopi再起動
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(true);

<<<<<<< HEAD
        // 腕の当たり判定を再有効化
        SetArmCollidersEnabled(true);
=======
        // 麻酔オブジェクトを削除
        if (target != null)
            Destroy(target);

        // 腕の当たり判定を再有効化
        SetArmCollidersEnabled(true);
        Debug.Log("当たり判定を有効かしました");

        Debug.Log("mocopiと腕Colliderを再アクティブ化しました。");
>>>>>>> Cshow
    }

    private void SetArmCollidersEnabled(bool enabled)
    {
        if (leftArmCollider != null)
            leftArmCollider.enabled = enabled;
        if (rightArmCollider != null)
            rightArmCollider.enabled = enabled;
    }
}

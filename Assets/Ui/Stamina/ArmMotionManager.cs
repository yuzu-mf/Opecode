using System.Collections;
using UnityEngine;

public class ArmMotionManager : MonoBehaviour
{
    [SerializeField] private GameObject mocopiSimpleReciever;
    [SerializeField] private float reactivateDelay = 3f; // 数秒後に復活

    [Header("腕のCollider（当たり判定）")]
    [SerializeField] private GameObject leftArmRoot;
    [SerializeField] private GameObject leftForeArmRoot;   // 左腕のルートオブジェクト（子含むCollider対象）
    [SerializeField] private GameObject rightArmRoot;  // 右腕のルートオブジェクト（子含むCollider対象）
    [SerializeField] private GameObject rightForeArmRoot;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("anesthesia") && gameObject.CompareTag("patient"))
        {
            // mocopi受信停止
            if (mocopiSimpleReciever != null)
                mocopiSimpleReciever.SetActive(false);

            // 麻酔オブジェクトのColliderを無効化（再衝突防止）
            if (other.gameObject.TryGetComponent(out Collider anesthesiaCollider))
                anesthesiaCollider.enabled = false;

            // 両腕のColliderを無効化（子オブジェクト含む）
            SetArmCollidersEnabledAll(false);

            // 一定時間後に再アクティブ化
            StartCoroutine(ReactivateTarget(other.gameObject));
        }
    }

    private IEnumerator ReactivateTarget(GameObject target)
    {
        yield return new WaitForSeconds(reactivateDelay);

        // mocopi受信再開
        if (mocopiSimpleReciever != null)
            mocopiSimpleReciever.SetActive(true);

        // 麻酔オブジェクトを削除
        if (target != null)
            Destroy(target);

        // 両腕のColliderを再有効化
        SetArmCollidersEnabledAll(true);
    }

    private void SetArmCollidersEnabledAll(bool enabled)
    {
        if (leftArmRoot != null)
        {
            var colliders = leftArmRoot.GetComponentsInChildren<Collider>(true);
            foreach (var c in colliders)
                c.enabled = enabled;
        }

        if (rightArmRoot != null)
        {
            var colliders = rightArmRoot.GetComponentsInChildren<Collider>(true);
            foreach (var c in colliders)
                c.enabled = enabled;
        }
        if (leftForeArmRoot != null)
        {
            var colliders = leftForeArmRoot.GetComponentsInChildren<Collider>(true);
            foreach (var c in colliders)
                c.enabled = enabled;
        }

        if (rightForeArmRoot != null)
        {
            var colliders = rightForeArmRoot.GetComponentsInChildren<Collider>(true);
            foreach (var c in colliders)
                c.enabled = enabled;
        }
    }
}


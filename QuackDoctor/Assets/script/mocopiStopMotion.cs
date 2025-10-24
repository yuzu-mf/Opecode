using Leap;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mocopiStopMotion : MonoBehaviour
{
    [SerializeField] private GameObject mocopiSimpleReciever;
    [SerializeField] private Collision syringe;
    [SerializeField] private float reactivateDelay = 3f; // 数秒後に復活（時間はInspectorで変更可）

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("anesthesia") && gameObject.CompareTag("patient"))
        {
            // 一度mocopiSimpleRecieverとGrabHelperを非アクティブにして、自分を破棄
            mocopiSimpleReciever.SetActive(false);
            Debug.Log("a");
            other.gameObject.GetComponent<Collider>().enabled = false;
            
            // 数秒後に再アクティブ化処理を呼ぶ
            StartCoroutine(ReactivateTarget(other.gameObject));
        }
    }

    private IEnumerator ReactivateTarget(GameObject target)
    {
        yield return new WaitForSeconds(reactivateDelay);

        if (mocopiSimpleReciever != null)
        {
            mocopiSimpleReciever.SetActive(true);
            Destroy(target.gameObject);
        }
    }
}

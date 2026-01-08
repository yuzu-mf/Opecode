using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Fusion;

public class SurgeryTool : MonoBehaviour
{
    public TextMeshProUGUI clearText; // UI参照（Inspectorで割り当て）

    //private bool isSceneChange = false;

    //private float time = 0.0f;
    //private GameObject mesObject;

    private void Start()
    {
        // 事前に参照しておく
        //mesObject = GameObject.FindWithTag("mes");
    }
    private void Update()
    {
    }
    private void OnTriggerEnter(Collider other)
    {
        // --- メスで皮膚を消す ---
        //if (mesObject!=null && other.CompareTag("skin"))
        //{
        //    Destroy(other.gameObject);
        //    mesObject.SetActive(false);
        //    // 非表示にする
        //    time += Time.deltaTime; // 3秒経過したら
        //    if (time >= 3f)
        //    {
        //        mesObject.SetActive(true);
        //    }
        //    Debug.Log("皮膚を切開しました！");
        //}

        // --- 注射器で臓器の色を変える ---
        //if (CompareTag("syringe") && other.CompareTag("organ"))
        //{
        //    Debug.Log("臓器に注射成功 → 緑色に変化 & クリア！");
        //}
    }

    // 掴んだ瞬間に呼ばれる想定
    //public void OnGrab(NetworkObject box, PlayerRef player)
    //{
    //    if (box.HasStateAuthority)
    //    {
    //        // まだ誰も掴んでなければ掴んだ人に権限を渡す
    //        if (!box.HasInputAuthority)
    //        {
    //            box.AssignInputAuthority(player);
    //        }
    //    }
    //}

    // 離した瞬間に呼ばれる想定
    //public void OnRelease(NetworkObject box)
    //{
    //    if (box.HasStateAuthority)
    //    {
    //        // 掴んでいた人の権限を外す
    //        box.RemoveInputAuthority();
    //    }
    //}
}

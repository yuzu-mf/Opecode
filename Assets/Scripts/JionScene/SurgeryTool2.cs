using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Fusion;

public class SurgeryTool2 : NetworkBehaviour
{
    public TextMeshProUGUI clearText; // UI参照（Inspectorで割り当て）

    private bool isSceneChange = false;
    private float time = 0.0f;

    public override void FixedUpdateNetwork()
    {
        // シーン遷移処理（ローカルだけでOK）
        if (isSceneChange)
        {
            time += Runner.DeltaTime;
            if (time > 1.0f)
            {
                // ローカルでのみシーン変更
                if (Object.HasInputAuthority)
                {
                    SceneManager.LoadScene("ResultScene");
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Object.HasInputAuthority) return; // 他プレイヤーは処理しない

        // --- メスで皮膚を消す ---
        if (CompareTag("mes") && other.CompareTag("skin"))
        {
            if (other.TryGetComponent<NetworkObject>(out NetworkObject netObj))
            {
                if (netObj.HasStateAuthority)
                {
                    Runner.Despawn(netObj); // Fusion で削除
                    Debug.Log("皮膚を切開しました！");
                }
            }
        }

        // --- 注射器で臓器の色を変える ---
        if (CompareTag("syringe") && other.CompareTag("organ"))
        {
            Renderer organRenderer = other.GetComponent<Renderer>();
            if (organRenderer != null)
            {
                organRenderer.material.color = Color.green; // 緑にする
                RefereeManager.isWinner = true;
                isSceneChange = true;
            }
            Debug.Log("臓器に注射成功 → 緑色に変化 & クリア！");
        }

        // 注射器が患者に刺さったと仮定するタグチェック
        if (CompareTag("syringe") && other.CompareTag("patient"))
        {
            // プレイヤーのカメラオブジェクトを探す
            AnesthesiaEffectController aec = FindObjectOfType<AnesthesiaEffectController>();
            if (aec != null)
            {
                // エフェクト発動！
                aec.TriggerAnesthesiaEffect();
                Debug.Log("麻酔が注入されました。エフェクト発動！");
            }
        }
    }

    // 掴んだ瞬間に呼ばれる想定
    public void OnGrab(NetworkObject box, PlayerRef player)
    {
        if (box.HasStateAuthority)
        {
            // まだ誰も掴んでなければ掴んだ人に権限を渡す
            if (!box.HasInputAuthority)
            {
                box.AssignInputAuthority(player);
            }
        }
    }

    // 離した瞬間に呼ばれる想定
    public void OnRelease(NetworkObject box)
    {
        if (box.HasStateAuthority)
        {
            // 掴んでいた人の権限を外す
            box.RemoveInputAuthority();
        }
    }
}
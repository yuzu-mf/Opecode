using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SurgeryTool : MonoBehaviour
{
    public TextMeshProUGUI clearText; // UI参照（Inspectorで割り当て）

    private bool isSceneChange = false;

    private float time = 0.0f;
    private void Update()
    {
        if (isSceneChange==true)
        {
            time += Time.deltaTime;
            if(time>1.0f)
            {
                SceneManager.LoadScene("ResultScene");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // --- メスで皮膚を消す ---
        if (CompareTag("mes") && other.CompareTag("skin"))
        {
            Destroy(other.gameObject);
            Debug.Log("皮膚を切開しました！");
        }

        // --- 注射器で臓器の色を変える ---
        if (CompareTag("syringe") && other.CompareTag("organ"))
        {
            Renderer organRenderer = other.GetComponent<Renderer>();
            if (organRenderer != null)
            {
                organRenderer.material.color = Color.green; // 緑にする

                isSceneChange = true;
            }

            Debug.Log("臓器に注射成功 → 緑色に変化 & クリア！");
        }
    }
}

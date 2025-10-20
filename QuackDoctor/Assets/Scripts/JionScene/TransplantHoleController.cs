using UnityEngine;

public class TransplantHoleController : MonoBehaviour
{
    // --- インスペクター設定 ---
    [Header("移植対象のタグ")]
    [SerializeField] private string newOrganTag = "NewOrgan";
    [SerializeField] private string oldOrganTag = "organ"; // 古い臓器のタグ

    [Header("タイマー設定")]
    [SerializeField] private float transplantTime = 3.0f; // 移植に必要な秒数

    // --- 内部状態管理 ---
    private float timer = 0.0f; // 移植タイマー
    private bool isTransplanting = false; // 移植処理中フラグ
    private bool isTransplanted = false; // 移植完了フラグ

    private Transform newOrganTransform = null; // スナップ対象の新しい臓器

    // 古い臓器が回収済みかどうかのチェック (今回はシンプルにタグをチェック)
    private bool IsOldOrganRemoved()
    {
        // シーン内に Organタグを持つオブジェクトが存在しないことを確認する
        // ※このチェック方法はパフォーマンスに影響を与える可能性があるため、
        // 実際の運用では古い臓器のDestroy時にフラグを立てる方がベター
        return GameObject.FindWithTag(oldOrganTag) == null;
    }


    void Update()
    {
        // 既に移植完了していたら、タイマーや接触処理は無視
        if (isTransplanted)
        {
            // 移植成功後、新しい臓器を穴にスナップさせる
            if (newOrganTransform != null)
            {
                newOrganTransform.position = transform.position;
                newOrganTransform.rotation = transform.rotation;

                // 物理演算を無効化
                Rigidbody rb = newOrganTransform.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
            }
            return;
        }

        // 移植処理中の場合
        if (isTransplanting)
        {
            // 1. タイマーを進める
            timer += Time.deltaTime;

            // 2. 臓器が穴から離れたら処理をリセット
            if (newOrganTransform == null || !newOrganTransform.GetComponent<Collider>().bounds.Intersects(GetComponent<Collider>().bounds))
            {
                Debug.Log("臓器が離れたため、移植タイマーをリセットしました。");
                isTransplanting = false;
                timer = 0.0f;
                newOrganTransform = null;
                return;
            }

            // 3. 規定時間経過したら移植成功
            if (timer >= transplantTime)
            {
                isTransplanted = true;
                isTransplanting = false;

                Debug.Log("治療しました！ (臓器移植成功: " + transplantTime + "秒経過)");

                // 穴のColliderを無効にして、再トリガーを防ぐ
                GetComponent<Collider>().enabled = false;
            }
        }
    }


    private void OnTriggerStay(Collider other)
    {
        // 既に移植完了していたら何もしない
        if (isTransplanted) return;

        // 1. 古い臓器が取り除かれているかチェック
        if (!IsOldOrganRemoved())
        {
            // 古い臓器が残っている場合は処理しない（※回収ロジックは別途必要）
            return;
        }

        // 2. 新しい臓器が触れているかチェック
        if (other.CompareTag(newOrganTag))
        {
            // 移植が始まっていなければ、開始フラグをON
            if (!isTransplanting)
            {
                Debug.Log("新しい臓器が正しい位置に確認されました。移植タイマー開始...");
                isTransplanting = true;
                // スナップと離脱チェックのためにTransformを保持
                newOrganTransform = other.transform;
            }
        }
    }

    // 臓器が離れた時に念のためタイマーをリセットしたい場合は、OnTriggerExitも使う
    // 今回はUpdate内のIntersectsチェックで代用
    private void OnTriggerExit(Collider other)
    {
        // 離れたオブジェクトが移植中の臓器だった場合、念のためタイマーをリセット
        if (isTransplanting && other.transform == newOrganTransform)
        {
            isTransplanting = false;
            timer = 0.0f;
            newOrganTransform = null;
            Debug.Log("臓器が腹の穴から出たためタイマーリセット（OnTriggerExit）");
        }
    }
}
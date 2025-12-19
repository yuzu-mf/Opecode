using UnityEngine;
using System.Linq; // Colliderを検出するために必要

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

    // この穴のCollider
    private Collider holeCollider;

    void Start()
    {
        holeCollider = GetComponent<Collider>();
        if (holeCollider == null)
        {
            Debug.LogError("TransplantHoleControllerにはColliderが必要です！");
            enabled = false;
        }
    }

    void Update()
    {
        // 既に移植完了していたら、スナップ処理だけを行う
        if (isTransplanted)
        {
            if (newOrganTransform != null)
            {
                newOrganTransform.position = transform.position;
                newOrganTransform.rotation = transform.rotation;

                // 物理演算を無効化
                Rigidbody rb = newOrganTransform.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }
            }
            return;
        }

        // 移植処理中の場合
        if (isTransplanting)
        {
            // 1. 古い臓器がこの穴の領域に入っていないかチェック
            if (IsOldOrganInHoleArea())
            {
                Debug.Log("【STOP】古い臓器がまだ腹の穴に入っているため、タイマーをリセット！");
                ResetTransplant();
                return;
            }

            // 2. 新しい臓器が離れたら処理をリセット
            if (newOrganTransform == null || !newOrganTransform.GetComponent<Collider>().bounds.Intersects(holeCollider.bounds))
            {
                Debug.Log("新しい臓器が腹の穴から離れたため、タイマーをリセットしました。");
                ResetTransplant();
                return;
            }

            // 3. タイマーを進める
            timer += Time.deltaTime;

            // 4. 規定時間経過したら移植成功
            if (timer >= transplantTime)
            {
                isTransplanted = true;
                isTransplanting = false;
                Debug.Log("治療しました！ (臓器移植成功: " + transplantTime + "秒経過)");

                // 穴のColliderを無効にして、再トリガーを防ぐ
                holeCollider.enabled = false;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (isTransplanted) return;

        // 新しい臓器が触れているかチェック
        if (other.CompareTag(newOrganTag))
        {
            // 古い臓器が穴に入っていたら、移植は開始しない
            if (IsOldOrganInHoleArea())
            {
                Debug.Log("古い臓器が穴にいるため、移植を開始できません。");
                ResetTransplant();
                return;
            }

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

    // --- 新しいチェックロジック ---
    private bool IsOldOrganInHoleArea()
    {
        // 穴のCollider領域内に存在するすべてのColliderを取得
        Collider[] colliders = Physics.OverlapBox(
            holeCollider.bounds.center,
            holeCollider.bounds.extents,
            transform.rotation,
            LayerMask.GetMask("Default") // LayerMaskは環境に合わせて調整
        );

        // 検出されたColliderの中に、古い臓器のタグを持つものがあるかチェック
        foreach (Collider col in colliders)
        {
            if (col.CompareTag(oldOrganTag))
            {
                // そのオブジェクトがこの穴自体ではないことを確認
                if (col.gameObject != gameObject)
                {
                    return true; // 古い臓器が穴の領域内にいる
                }
            }
        }
        return false; // 古い臓器はいない
    }

    private void ResetTransplant()
    {
        isTransplanting = false;
        timer = 0.0f;
        // newOrganTransform は UpdateでNullチェックされるため、ここではクリアしない
    }

    private void OnTriggerExit(Collider other)
    {
        // 離れたオブジェクトが移植中の臓器だった場合、念のためタイマーをリセット
        if (isTransplanting && other.transform == newOrganTransform)
        {
            ResetTransplant();
        }
    }
}
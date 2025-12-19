using UnityEngine;

public class PositionConstraint_TagControl : MonoBehaviour
{
    // --- Inspectorで設定する項目 ---

    [SerializeField] private Transform leverHandle;      // レバーの持ち手 (動かすオブジェクト)
    [SerializeField] private float returnSpeed = 5f;     // 中心に戻る速さ (値が大きいほど速い)

    [Header("設定")]
    [SerializeField] private string handTag = "Hand";    // 手のColliderに設定するTag名を入力

    // --- 内部変数 ---
    private Vector3 initialLocalPosition;
    private Rigidbody rb;
    private int contactCount = 0; // 手のColliderとの接触数をカウント

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbodyがアタッチされていません！");
            return;
        }

        // レバーの中心座標をローカル座標で記憶
        initialLocalPosition = leverHandle.localPosition;
    }

    void Update()
    {
        // ★ 接触がない場合 (contactCount == 0) のみ、中心に戻す処理を実行
        if (contactCount == 0)
        {
            // 1. レバーを滑らかに初期位置 (initialLocalPosition) に近づける
            leverHandle.localPosition = Vector3.Lerp(
                leverHandle.localPosition,
                initialLocalPosition,
                Time.deltaTime * returnSpeed
            );

            // 2. Rigidbodyの位置も同じ座標に強制修正 (物理的なズレ防止)
            if (leverHandle.parent == null)
            {
                rb.position = leverHandle.localPosition;
            }
            else
            {
                rb.position = leverHandle.parent.TransformPoint(leverHandle.localPosition);
            }

            // 3. 慣性をリセット (ブレ防止)
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    // --- 接触判定ロジック ---

    // 手のColliderが触れた瞬間
    private void OnTriggerEnter(Collider other)
    {
        // 触れた相手のタグが「handTag」と一致するか確認
        if (other.gameObject.CompareTag(handTag))
        {
            contactCount++; // 接触数を増やす
            Debug.Log($"レバーが{handTag}に触れた: 復帰処理を停止 (現在の接触数: {contactCount})");
        }
    }

    // 手のColliderが離れた瞬間
    private void OnTriggerExit(Collider other)
    {
        // 離れた相手のタグが「handTag」と一致するか確認
        if (other.gameObject.CompareTag(handTag))
        {
            contactCount--; // 接触数を減らす

            // 接触数がマイナスにならないようにガード（念のため）
            if (contactCount < 0) contactCount = 0;

            if (contactCount == 0)
            {
                Debug.Log($"レバーが{handTag}から離れた: 復帰処理を再開");
            }
        }
    }
}
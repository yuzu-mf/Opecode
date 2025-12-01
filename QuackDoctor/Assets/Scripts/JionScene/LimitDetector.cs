using UnityEngine;

public class LimitDetector : MonoBehaviour
{
    // --- Inspectorで設定する項目（4方向分のTag名を設定） ---

    [Header("端のColliderに設定するTag名")]
    [SerializeField] private string leftLimitTag = "LeftLimit";
    [SerializeField] private string rightLimitTag = "RightLimit";
    [SerializeField] private string forwardLimitTag = "ForwardLimit";
    [SerializeField] private string backLimitTag = "BackLimit";

    // --- 外部公開用 Bool フラグ ---
    [Header("現在の接触状態")]
    [HideInInspector] public bool isHittingLeftLimit = false;
    [HideInInspector] public bool isHittingRightLimit = false;
    [HideInInspector] public bool isHittingForwardLimit = false;
    [HideInInspector] public bool isHittingBackLimit = false;

    // レバーが端のColliderに触れた瞬間
    private void OnTriggerEnter(Collider other)
    {
        CheckLimitStatus(other, true);
    }

    // レバーが端のColliderから離れた瞬間
    private void OnTriggerExit(Collider other)
    {
        CheckLimitStatus(other, false);
    }

    // 衝突ステータスをチェックし、フラグを更新する共通関数
    private void CheckLimitStatus(Collider other, bool status)
    {
        string tagName = other.gameObject.tag; // 衝突したオブジェクトのタグを取得

        // Tag名と一致するかチェックして、対応するboolフラグを更新

        if (tagName == leftLimitTag)
        {
            isHittingLeftLimit = status;
            // 【★デバッグログ追加】
            Debug.Log($"左端 ({leftLimitTag}) に **{(status ? "当たった" : "離れた")}**! 🚩");
        }
        else if (tagName == rightLimitTag)
        {
            isHittingRightLimit = status;
            // 【★デバッグログ追加】
            Debug.Log($"右端 ({rightLimitTag}) に **{(status ? "当たった" : "離れた")}**! 🚩");
        }
        else if (tagName == forwardLimitTag)
        {
            isHittingForwardLimit = status;
            // 【★デバッグログ追加】
            Debug.Log($"前端 ({forwardLimitTag}) に **{(status ? "当たった" : "離れた")}**! 🚩");
        }
        else if (tagName == backLimitTag)
        {
            isHittingBackLimit = status;
            // 【★デバッグログ追加】
            Debug.Log($"後端 ({backLimitTag}) に **{(status ? "当たった" : "離れた")}**! 🚩");
        }
    }
}
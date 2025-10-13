using UnityEngine;

public class CameraRollFix : MonoBehaviour
{
    [SerializeField] private Transform headTransform;     // 頭ボーン
    [SerializeField] private Transform bodyTransform;     // 体（胸やRootなど正面を向く基準）
    [SerializeField] private Vector3 positionOffset = new Vector3(0, 0.1f, 0f); // 頭位置からの微調整

    void LateUpdate()
    {
        if (headTransform == null || bodyTransform == null) return;

        // 頭のワールド座標を取得してオフセットを適用
        transform.position = headTransform.position + headTransform.rotation * positionOffset;

        // 体の向きを基準にする（ロールなし）
        Quaternion targetRotation = Quaternion.Euler(0f, bodyTransform.eulerAngles.y, 0f);

        // カメラを体の正面方向に向ける
        transform.rotation = targetRotation;
    }
}

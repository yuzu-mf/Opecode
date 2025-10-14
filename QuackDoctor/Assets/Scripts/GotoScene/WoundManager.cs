using UnityEngine;

public class WoundManager : MonoBehaviour
{
    [Header("患部候補位置（5つ）")]
    [SerializeField] private Transform[] woundPositions = new Transform[5];

    private enum WoundType
    {
        Injection,  // 注射
        Fracture,   // 骨折
        Transplant  // 移植
    }

    private Transform selectedPosition;
    private WoundType selectedType;

    /// <summary>
    /// マネージャーから呼ばれるメイン処理
    /// </summary>
    public void DecideWound()
    {
        if (woundPositions == null || woundPositions.Length == 0)
        {
            Debug.LogWarning("患部位置が設定されていません！");
            return;
        }

        // ランダムで位置を選ぶ
        int posIndex = Random.Range(0, woundPositions.Length);
        selectedPosition = woundPositions[posIndex];

        // ランダムで種類を選ぶ
        int typeIndex = Random.Range(0, System.Enum.GetValues(typeof(WoundType)).Length);
        selectedType = (WoundType)typeIndex;

        // 結果をログ出力
        Debug.Log($"患部決定！ 種類：{selectedType} ／ 位置：{selectedPosition.name}（{selectedPosition.position}）");
    }
}
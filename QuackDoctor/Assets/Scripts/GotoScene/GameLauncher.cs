using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("患部管理スクリプト参照")]
    [SerializeField] private WoundManager woundManager;

    private void Start()
    {
        // 開始時に呼び出す例（実際は手術進行タイミングなどでもOK）
        if (woundManager != null)
        {
            Debug.Log("GameManager：患部決定処理を開始します。");
            woundManager.DecideWound();
        }
        else
        {
            Debug.LogError("GameManager：WoundManagerの参照が設定されていません！");
        }
    }
}
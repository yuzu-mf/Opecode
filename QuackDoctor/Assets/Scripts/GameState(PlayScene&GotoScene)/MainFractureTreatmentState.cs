using UnityEngine;

public class MainFractureTreatmentState : IGameState
{
    private bool isHealed = false;
    private GameObject fractureTriggerInstance;

    public void Enter(GameManager manager)
    {
        Debug.Log("状態：骨折治療処理に入りました。");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Fracture);

        // 指定位置（赤パーティクル位置）に骨折プレハブを生成
        var spawnPoint = woundManager?.GetWoundPosition(WoundManager.WoundType.Fracture);
        var prefab = woundManager?.GetFractureTriggerPrefab();

        if (spawnPoint != null && prefab != null)
        {
            fractureTriggerInstance = GameObject.Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            // コールバック用にGameManager参照を渡す
            fractureTriggerInstance.GetComponent<FractureTrigger>()?.Initialize(manager, this);
        }
    }

    public void Update(GameManager manager)
    {
        // 特に処理なし（トリガーが当たるまで待機）
    }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Fracture);
        Debug.Log("骨折治療完了 → 次へ");

        // トリガー削除
        if (fractureTriggerInstance != null)
        {
            GameObject.Destroy(fractureTriggerInstance);
        }
    }

    // 包帯が触れたときに呼ばれる
    public void OnFractureHealed(GameManager manager)
    {
        if (isHealed) return;

        isHealed = true;
        Exit(manager);
        manager.ChangeState(new InjectionTreatmentState());
    }
}
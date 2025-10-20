using UnityEngine;

public class FractureTreatmentState : IGameState
{
    private bool isHealed = false;

    public void Enter(GameManager manager)
    {
        Debug.Log("状態：骨折治療処理に入りました。");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Fracture);
    }

    public void Update(GameManager manager)
    {
        // 今はスペースキーで次へ進む
        if (Input.GetKeyDown(KeyCode.P) && !isHealed)
        {
            isHealed = true;

            // Exit処理実行
            Exit(manager);

            // 次のステートへ遷移
            manager.ChangeState(new InjectionTreatmentState());
        }
    }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Fracture);
        Debug.Log("骨折治療完了 → 次へ");
    }
}
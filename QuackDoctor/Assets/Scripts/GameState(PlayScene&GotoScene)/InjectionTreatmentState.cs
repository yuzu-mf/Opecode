using UnityEngine;

public class InjectionTreatmentState : IGameState
{
    private bool isHealed = false;

    public void Enter(GameManager manager)
    {
        Debug.Log("状態：注射治療処理に入りました。");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Injection);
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
            manager.ChangeState(new TransplantTreatmentState());
        }
    }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Injection);
        Debug.Log("注射治療完了 → 次へ");
    }
}
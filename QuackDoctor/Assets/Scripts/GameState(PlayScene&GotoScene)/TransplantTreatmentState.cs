using UnityEngine;

public class TransplantTreatmentState : IGameState
{
    private bool isHealed = false;

    public void Enter(GameManager manager)
    {
        Debug.Log("状態：移植切開治療処理に入りました。");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Transplant);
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
            manager.ChangeState(new SurgeryCompleteState());
        }
    }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Transplant);
        Debug.Log("移植治療完了 → 手術完了へ");
    }
}
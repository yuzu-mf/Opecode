using UnityEngine;

public class BeforeStartState : IGameState
{
    private bool isDone = false;

    public void Enter(GameManager manager)
    {
        Debug.Log("状態：開始前処理に入りました。");
    }

    public void Update(GameManager manager)
    {
        if (Input.GetKeyDown(KeyCode.P) && !isDone)
        {
            isDone = true;
            Exit(manager);
            manager.ChangeState(new DecideWoundState());
        }
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("開始前処理完了 → 次へ");
    }
}
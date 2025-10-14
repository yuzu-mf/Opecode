using UnityEngine;

public class DecideWoundState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("状態：患部決定処理に入りました。");

        var woundManager = manager.GetWoundManager();
        woundManager?.DecideAllWounds();
    }

    public void Update(GameManager manager) { }

    public void Exit(GameManager manager)
    {
        Debug.Log("患部決定処理を終了します。");
    }
}
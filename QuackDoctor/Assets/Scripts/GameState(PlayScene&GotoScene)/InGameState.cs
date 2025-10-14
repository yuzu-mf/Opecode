using UnityEngine;

public class InGameState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("状態：ゲーム中処理に入りました。");
    }

    public void Update(GameManager manager)
    {
        // ゲームプレイ中の進行処理など
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("ゲーム中処理を終了します。");
    }
}
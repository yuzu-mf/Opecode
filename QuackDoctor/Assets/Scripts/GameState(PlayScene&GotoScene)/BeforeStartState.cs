using UnityEngine;

public class BeforeStartState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("状態：開始前処理に入りました。");
    }

    public void Update(GameManager manager)
    {
        // ここで準備演出を行う想定
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("開始前処理を終了します。");
    }
}
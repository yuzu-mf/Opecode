using UnityEngine;

public class CuttingState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("状態：切開処理に入りました。");
        // 切開アニメーション開始など
    }

    public void Update(GameManager manager)
    {
        // 切開中の経過など
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("切開処理を終了します。");
    }
}

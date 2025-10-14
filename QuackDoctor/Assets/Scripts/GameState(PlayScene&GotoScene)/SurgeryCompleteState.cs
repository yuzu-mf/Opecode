using UnityEngine;

public class SurgeryCompleteState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("状態：手術完了処理に入りました。");
    }

    public void Update(GameManager manager)
    {
        // 完了アニメーションや結果表示
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("手術完了処理を終了します。");
    }
}
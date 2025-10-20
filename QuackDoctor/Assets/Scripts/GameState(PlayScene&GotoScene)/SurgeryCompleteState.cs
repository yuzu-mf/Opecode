using UnityEngine;

public class SurgeryCompleteState : IGameState
{
    private bool isDone = false;

    public void Enter(GameManager manager)
    {
        Debug.Log("状態：手術完了処理に入りました。");
    }

    public void Update(GameManager manager)
    {
        // 今はスペースキーで次へ進む
        if (Input.GetKeyDown(KeyCode.P) && !isDone)
        {
            isDone = true;

            // Exit処理実行
            Exit(manager);

            // 次のステートへ遷移
            manager.ChangeState(new SceneChangeState());
        }
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("手術完了処理を終了します。");
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("状態：シーンチェンジ処理に入りました。");

        SceneManager.LoadScene("ResultScene");
    }

    public void Update(GameManager manager)
    {
        // 将来的にシーンフェードなどを実装可能
    }

    public void Exit(GameManager manager)
    {
        Debug.Log("シーンチェンジ処理を終了します。");
    }
}
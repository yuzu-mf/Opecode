using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("患部管理スクリプト参照")]
    [SerializeField] private WoundManager woundManager;

    private IGameState currentState;
    private bool isTransitioning = false;

    private void Start()
    {
        ChangeState(new BeforeStartState());
    }

    private void Update()
    {
        if (currentState == null) return;

        currentState.Update(this);

        // デバッグ：スペースで次のステートへ進行
        //if (Input.GetKeyDown(KeyCode.Space) && !isTransitioning)
        //{
        //    AdvanceToNextState();
        //}
    }

    /// <summary>
    /// ステートを切り替える
    /// </summary>
    public void ChangeState(IGameState newState)
    {
        if (isTransitioning) return; // 二重呼び出し防止

        isTransitioning = true;
        if (currentState != null)
            currentState.Exit(this);

        currentState = newState;

        if (currentState != null)
            currentState.Enter(this);

        isTransitioning = false;
    }

    public WoundManager GetWoundManager() => woundManager;
}
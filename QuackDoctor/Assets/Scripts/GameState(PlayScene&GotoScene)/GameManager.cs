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
        if (Input.GetKeyDown(KeyCode.Space) && !isTransitioning)
        {
            AdvanceToNextState();
        }
    }

    /// <summary>
    /// ステートを切り替える
    /// </summary>
    public void ChangeState(IGameState newState)
    {
        isTransitioning = true;

        if (currentState != null)
            currentState.Exit(this);

        currentState = newState;

        if (currentState != null)
            currentState.Enter(this);

        isTransitioning = false;
    }

    /// <summary>
    /// スペースキーで進行（デバッグ用）
    /// </summary>
    private void AdvanceToNextState()
    {
        switch (currentState)
        {
            case BeforeStartState:
                ChangeState(new DecideWoundState());
                break;

            case DecideWoundState:
                ChangeState(new FractureTreatmentState());
                break;

            case FractureTreatmentState:
                ChangeState(new InjectionTreatmentState());
                break;

            case InjectionTreatmentState:
                ChangeState(new TransplantTreatmentState());
                break;

            case TransplantTreatmentState:
                ChangeState(new SurgeryCompleteState());
                break;

            case SurgeryCompleteState:
                ChangeState(new SceneChangeState());
                break;

            case SceneChangeState:
                Debug.Log("シーンチェンジ処理（未実装）");
                break;
        }
    }

    public WoundManager GetWoundManager() => woundManager;
}
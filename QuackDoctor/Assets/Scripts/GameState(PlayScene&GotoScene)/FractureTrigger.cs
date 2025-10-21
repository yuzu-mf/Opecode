using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FractureTrigger : MonoBehaviour
{
    private GameManager manager;
    private MainFractureTreatmentState state;

    [Header("包帯のタグ名")]
    [SerializeField] private string bandageTag = "Bandage";

    private bool triggered = false;

    public void Initialize(GameManager manager, MainFractureTreatmentState state)
    {
        this.manager = manager;
        this.state = state;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        // 包帯が触れたら治療完了
        if (other.CompareTag(bandageTag))
        {
            Debug.Log("包帯が骨折部位に触れました。治療完了！");
            triggered = true;
            state.OnFractureHealed(manager);
        }
    }
}
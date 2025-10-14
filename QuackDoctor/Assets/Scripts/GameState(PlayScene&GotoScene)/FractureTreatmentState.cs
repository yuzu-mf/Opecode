using UnityEngine;

public class FractureTreatmentState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("ó‘ÔFœÜ¡—Ãˆ—‚É“ü‚è‚Ü‚µ‚½B");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Fracture);
    }

    public void Update(GameManager manager) { }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Fracture);
        Debug.Log("œÜ¡—ÃŠ®—¹ ¨ Ÿ‚Ö");
    }
}
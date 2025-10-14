using UnityEngine;

public class TransplantTreatmentState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("ó‘ÔFˆÚAØŠJ¡—Ãˆ—‚É“ü‚è‚Ü‚µ‚½B");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Transplant);
    }

    public void Update(GameManager manager) { }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Transplant);
        Debug.Log("ˆÚA¡—ÃŠ®—¹ ¨ èpŠ®—¹‚Ö");
    }
}
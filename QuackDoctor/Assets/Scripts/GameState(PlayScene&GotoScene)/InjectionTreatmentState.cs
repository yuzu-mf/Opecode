using UnityEngine;

public class InjectionTreatmentState : IGameState
{
    public void Enter(GameManager manager)
    {
        Debug.Log("ó‘ÔF’Ë¡—Ãˆ—‚É“ü‚è‚Ü‚µ‚½B");

        var woundManager = manager.GetWoundManager();
        woundManager?.ShowActiveWound(WoundManager.WoundType.Injection);
    }

    public void Update(GameManager manager) { }

    public void Exit(GameManager manager)
    {
        var woundManager = manager.GetWoundManager();
        woundManager?.PlayHealParticle(WoundManager.WoundType.Injection);
        Debug.Log("’Ë¡—ÃŠ®—¹ ¨ Ÿ‚Ö");
    }
}
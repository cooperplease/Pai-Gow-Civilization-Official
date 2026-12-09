using UnityEngine;

public class CorunthiasDialogue : CPUCardPlayer
{
    private bool summoningSickTutorial = false;
    private bool preambleGiven = false;
    private bool declareAttackersTutorial = false;
    private bool cardDiedTutorial = false;
    private bool tieTutorial = false;
    private bool blockersTutorial = false;
    
    public CorunthiasDialogue(CPUCardPlayerData cpuData) : base(cpuData) { }

    public override void SetupDialogueTriggerCallbacks(TriggerEventSystem triggerEventSystem)
    {
        triggerEventSystem.AddDialogueTrigger("RoundStart", RoundStartDialogue);
        triggerEventSystem.AddDialogueTrigger("CardDied", CardDiedDialogue);
        triggerEventSystem.AddDialogueTrigger("PlayerLostLife", LostLifeDialogue);
    }

    public new void RoundStartDialogue(GameEvent gameEvent)
    {
        ToastManager.Instance?.ShowToast("toast_corunthias_roundStart");
    }

    public new void CardDiedDialogue(GameEvent gameEvent)
    {
        
        if (gameEvent.card.state.owner == this) ToastManager.Instance?.ShowToast("toast_corunthias_cardDies");
        else ToastManager.Instance?.ShowToast("toast_corunthias_cardKill");
    }

    public void LostLifeDialogue(GameEvent gameEvent)
    {
        if (gameEvent.player == this) ToastManager.Instance?.ShowToast("toast_corunthias_takeDamage");
        else ToastManager.Instance?.ShowToast("toast_corunthias_dealDamage");
    }
}

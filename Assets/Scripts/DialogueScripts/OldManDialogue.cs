using UnityEngine;

public class OldManDialogue : CPUCardPlayer
{
    public OldManDialogue(CPUCardPlayerData cpuData) : base(cpuData) { }

    public override void SetupDialogueTriggerCallbacks(TriggerEventSystem triggerEventSystem)
    {
        triggerEventSystem.AddDialogueTrigger("RoundStart", RoundStartDialogue);
        triggerEventSystem.AddDialogueTrigger("CardDied", CardDiedDialogue);
        triggerEventSystem.AddDialogueTrigger("PlayerLostLife", LostLifeDialogue);
    }

    public new void RoundStartDialogue(GameEvent gameEvent)
    {
        ToastManager.Instance?.ShowToast("toast_oldMan_roundStart");
    }

    public new void CardDiedDialogue(GameEvent gameEvent)
    {
        if (gameEvent.card.state.owner == this) ToastManager.Instance?.ShowToast("toast_oldMan_cardDies");
        else ToastManager.Instance?.ShowToast("toast_oldMan_cardKill");
    }

    public void LostLifeDialogue(GameEvent gameEvent)
    {
        if (gameEvent.player == this) ToastManager.Instance?.ShowToast("toast_oldMan_takeDamage");
        else ToastManager.Instance?.ShowToast("toast_oldMan_dealDamage");
    }
}

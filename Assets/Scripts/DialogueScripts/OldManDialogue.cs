using UnityEngine;

public class OldManDialogue : CPUCardPlayer
{
    private bool summoningSickTutorial = false;
    private bool preambleGiven = false;
    private bool declareAttackersTutorial = false;
    private bool cardDiedTutorial = false;
    private bool tieTutorial = false;
    private bool blockersTutorial = false;

    private int turn = 0;
    private int round = 0;
    
    public OldManDialogue(CPUCardPlayerData cpuData) : base(cpuData) { }

    public override void SetupDialogueTriggerCallbacks(TriggerEventSystem triggerEventSystem)
    {
        triggerEventSystem.AddDialogueTrigger("RoundStart", RoundStartDialogue);
        triggerEventSystem.AddDialogueTrigger("CardDied", CardDiedDialogue);
        triggerEventSystem.AddDialogueTrigger("PlayerLostLife", LostLifeDialogue);
        triggerEventSystem.AddDialogueTrigger("PlayerPlayedCard", CardEnteredDialogue);
        triggerEventSystem.AddDialogueTrigger("UntapStep", StartingPreambleDialogue);
        triggerEventSystem.AddDialogueTrigger("DeclareAttackersStep", DeclareAttackersTutorial);
        triggerEventSystem.AddDialogueTrigger("Tie", TieTutorial);
        triggerEventSystem.AddDialogueTrigger("CardDeclaredAttacker", BlockersTutorial);
    }

    public void CardEnteredDialogue(GameEvent gameEvent)
    {
        if (summoningSickTutorial == false)
        {
            if (!DialogueEvents.IsDialogueActive)
            {
                DialogueEvents.RequestDialogue("SummoningSickTutorial");
                summoningSickTutorial = true;
            }
        }
    }
    
    public void TieTutorial(GameEvent gameEvent)
    {
        if (tieTutorial == false)
        {
            if (!DialogueEvents.IsDialogueActive)
            {
                DialogueEvents.RequestDialogue("TieTutorial");
                tieTutorial = true;
            }
        }
    }
    
    public void BlockersTutorial(GameEvent gameEvent)
    {
        if (blockersTutorial == false && gameEvent.card.state.owner == this)
        {
            if (!DialogueEvents.IsDialogueActive)
            {
                DialogueEvents.RequestDialogue("BlockersTutorial");
                 blockersTutorial = true;
            }
        }
    }
    
    public void StartingPreambleDialogue(GameEvent gameEvent)
    {
        if (preambleGiven == false)
        {
            if (!DialogueEvents.IsDialogueActive)
            {
                DialogueEvents.RequestDialogue("TutorialPreamble");
                preambleGiven = true;
            }
            else
            {
                Debug.Log("Not Active");
            }
        }
        else
        {
            Debug.Log("var false");
        }
    }
    
    public void DeclareAttackersTutorial(GameEvent gameEvent)
    {
        if (turn < 1)
        {
            turn += 1;
            return;
        }
        if (declareAttackersTutorial == false)
        {
            if (!DialogueEvents.IsDialogueActive)
            {
                if (gameEvent.player == this) return;
                DialogueEvents.RequestDialogue("AttackingTutorial");
                declareAttackersTutorial = true;
            }
            else
            {
                Debug.Log("Not Active");
            }
        }
        else
        {
            Debug.Log("var false");
        }
    }

    public new void RoundStartDialogue(GameEvent gameEvent)
    {
        round += 1;
        switch (round)
        {
            case 1:
                break;
            case 2:
                DialogueEvents.RequestDialogue("RoundTwoTutorial");
                break;
            case 3:
                DialogueEvents.RequestDialogue("RoundThreeTutorial");
                break;
            default:
                break;
        }
        ToastManager.Instance?.ShowToast("toast_oldMan_roundStart");
    }

    public new void CardDiedDialogue(GameEvent gameEvent)
    {
        if (!cardDiedTutorial)
        {
            if (!DialogueEvents.IsDialogueActive)
            {
                DialogueEvents.RequestDialogue("DeathTutorial");
                cardDiedTutorial = true;
                return;
            }
            else
            {
                Debug.Log("Not Active");
            }
        }
        if (gameEvent.card.state.owner == this) ToastManager.Instance?.ShowToast("toast_oldMan_cardDies");
        else ToastManager.Instance?.ShowToast("toast_oldMan_cardKill");
    }

    public void LostLifeDialogue(GameEvent gameEvent)
    {
        if (gameEvent.player == this) ToastManager.Instance?.ShowToast("toast_oldMan_takeDamage");
        else ToastManager.Instance?.ShowToast("toast_oldMan_dealDamage");
    }
}

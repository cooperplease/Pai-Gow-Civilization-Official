using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class CPUCardPlayer : CardPlayer
{
    Personality personality;
    
    public CPUCardPlayer(CPUCardPlayerData cpuData) : base(cpuData.data)
    {
        this.personality = cpuData.personality;
    }

    public override void SetupDialogueTriggerCallbacks(TriggerEventSystem triggerEventSystem)
    {
        triggerEventSystem.AddDialogueTrigger("RoundStart", RoundStartDialogue);
        triggerEventSystem.AddDialogueTrigger("CardDied", CardDiedDialogue);
    }
    
    public void RoundStartDialogue(GameEvent gameEvent)
    {
        ToastManager.Instance?.ShowToast("DefaultRoundStart");
    }
    
    public void CardDiedDialogue(GameEvent gameEvent)
    {
        if(gameEvent.card.state.owner == this)ToastManager.Instance?.ShowToast("DefaultMyCardDied");
        else ToastManager.Instance?.ShowToast("DefaultYourCardDied");
    }
    
    public static CPUCardPlayer Create(CPUCardPlayerData cpuData)
    {
        switch (cpuData.data.name)
        {
            case "Old Man": return new OldManDialogue(cpuData);
            case "Corunthias": return new CorunthiasDialogue(cpuData);
            case "KittyMaezel":  return new KittyMaezelDialogue(cpuData);
            case "TheDoctor":  return new TheDoctorDialogue(cpuData);
            default: return new CPUCardPlayer(cpuData);
        }
    }
}

public class CPUCardPlayerData
{
    public Personality personality;
    public CardPlayerData data;

    public CPUCardPlayerData(String name, Personality personality, CardData[][] decks)
    {
        this.personality = personality;
        data = new CardPlayerData(decks, name);
    }
}

public enum Personality
{
    CONCIETED,
    ANGRY,
    SAD,
    AIRHEAD,
    COMPETITIVE,
    COLLECTOR
}


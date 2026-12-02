using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class NPCCardPlayer : CardPlayer
{
    Personality personality;
    public CardData[][] decks;
    
    public NPCCardPlayer(CPUCardPlayerData cpuData) : base(cpuData.data)
    {
        this.personality = cpuData.personality;
        this.decks = cpuData.decks;
    }
}

public class CPUCardPlayerData
{
    public Personality personality;
    public CardData[][] decks;
    public CardPlayerData data;

    public CPUCardPlayerData(String name, Personality personality, CardData[][] decks)
    {
        this.personality = personality;
        this.decks = decks;
        
        data = new CardPlayerData(this.decks, name);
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


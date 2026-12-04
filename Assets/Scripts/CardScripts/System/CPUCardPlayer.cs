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


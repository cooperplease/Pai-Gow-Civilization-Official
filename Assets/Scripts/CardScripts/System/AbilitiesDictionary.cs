using System;
using System.Collections.Generic;
using UnityEditor.U2D.Sprites;
using UnityEngine;

public static class Abilities
{
    public static Dictionary<String,List<TriggerData>> abilityDatabase = new Dictionary<String,List<TriggerData>>()
    {
    {"Hammond Banks", new  List<TriggerData>(){}},
    {"Cecilia Harper", new List<TriggerData>()},
    {"Jonesey the Dog", new List<TriggerData>()},
    {"The Golden Camembert", new  List<TriggerData>(){new TriggerData("CardEnteredZone",new IfSourceIsThisCard(new IfToIsZone(CardZone.ZoneType.INPLAY,new GiveCounters(-1,new AllCardsInPlay()))))}},
    };
}

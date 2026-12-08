using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

public static class GlobalVariables
{
    private static string decklist1 = "The Golden Camembert\nCecilia Harper\nFlasher\nCecilia Harper";
    private static string decklist2 = "Cecilia Harper\nCecilia Harper\nFlasher\nCecilia Harper";
    private static string decklist3 = "Cecilia Harper\nCecilia Harper\nFlasher\nCecilia Harper";

    private static CardPlayerData playerData;
    public static CardPlayerData PlayerData
    {
        get { 
            if(playerData == null)
            {
                playerData = new CardPlayerData(MakeDecks(), "Player");
                return playerData;
            }
            else
            {
                return playerData;
            }
        }
    }

    public static CardData[] GetBoosterContents(string opponent)
    {

        CardData[] deck =
        {
            CardDataLoader.GetCardData("Hammond Banks"),
            CardDataLoader.GetCardData("Hammond Banks"),
            CardDataLoader.GetCardData("Hammond Banks")
        };
        return deck;

        

        return new CardData[]
        {
            
        };
    }

    public static CardData[][] MakeDecks()
    {
        CardData[][] decks = new CardData[3][];
        decks[0] = MakeDeck(decklist1);
        decks[1] = MakeDeck(decklist2);
        decks[2] = MakeDeck(decklist3);
        return decks;
    }

    static CardData[] MakeDeck(string decklist)
    {
        string[] lines = decklist.Split('\n');
        CardData[] deck = new CardData[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            deck[i] = CardDataLoader.GetCardData(lines[i].Trim());
        }

        return deck;
    }
    
    
}

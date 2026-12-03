using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using UnityEngine;

public class CardSystemTest : MonoBehaviour
{
    public PlayingAreaVisual playingArea;
    public CardGameManager cardGameManager;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CardPlayer player1 = new HumanCardPlayer(GlobalVariables.PlayerData,playingArea);
        CardPlayer player2 = new CPUCardPlayer(new CPUCardPlayerData("Old Man",Personality.COLLECTOR,GlobalVariables.PlayerData.decks));
        cardGameManager = new CardGameManager(player1, player2,playingArea);
        StartTest();

    }
    
    async Task StartTest()
    {
        try
        {
            await cardGameManager.StartGame();
        }
        catch(Exception e)
        {
            Debug.Log(e);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
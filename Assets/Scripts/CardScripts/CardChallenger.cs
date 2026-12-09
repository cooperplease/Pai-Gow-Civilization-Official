using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Yarn.Unity;
using System.Threading.Tasks;

public class CardChallenger : MonoBehaviour
{
    public CardGamePrefabManager cardGamePrefabManager;
    public DialogueRunner  dialogueRunner;
    public String name;
    public Personality personality;
    public String gameResultYarnVariable = "$wonTutorialCardGame";
    public String gameResultYarnNode = "OldManPostGame";
    [TextArea(3, 10)]
    public string decklist1;
    [TextArea(3, 10)]
    public string decklist2;
    [TextArea(3, 10)]
    public string decklist3;
    [TextArea(3, 10)]
    public string packDecklist;
    
    [YarnCommand("StartGame")]
    public async void StartGame()
    {
        cardGamePrefabManager.pack = GetPack();
        List<CardData[]> decks = new List<CardData[]>();
        List<CardData> deck1 = new List<CardData>();
        foreach (String card in decklist1.Split('\n'))
        {
            deck1.Add(CardDataLoader.GetCardData(card));
        }
        List<CardData> deck2 = new List<CardData>();
        foreach (String card in decklist2.Split('\n'))
        {
            deck2.Add(CardDataLoader.GetCardData(card));
        }
        List<CardData> deck3 = new List<CardData>();
        foreach (String card in decklist3.Split('\n'))
        {
            deck3.Add(CardDataLoader.GetCardData(card));
        }
        decks.Add(deck1.ToArray());
        decks.Add(deck2.ToArray());
        decks.Add(deck3.ToArray());
        CPUCardPlayerData npcData = new CPUCardPlayerData(name, personality, decks.ToArray());
        
        HumanCardPlayer human = new HumanCardPlayer(GlobalVariables.PlayerData, cardGamePrefabManager.playingAreaVisual);
        CardPlayer winner = await cardGamePrefabManager.StartGame(human, CPUCardPlayer.Create(npcData));
        
        dialogueRunner.VariableStorage.SetValue(gameResultYarnVariable, winner == human);
        while (DialogueEvents.IsDialogueActive)
        {
            await  Awaitable.NextFrameAsync();
        }
        DialogueEvents.RequestDialogue(gameResultYarnNode);
    }

    public CardData[] GetPack()
    {
        String[] cards = packDecklist.Split('\n');
        CardData[] pack = new CardData[cards.Length];
        for (int i = 0; i < cards.Length; i++)
        {
            pack[i]=CardDataLoader.GetCardData(cards[i]);
        }
        return pack;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

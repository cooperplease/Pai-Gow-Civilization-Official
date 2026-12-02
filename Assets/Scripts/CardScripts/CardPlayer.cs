using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Android;

public class CardPlayer
{
    //player stats
    public readonly String name;
    public readonly String cpuType;
    public int life { get; private set; }
    private int cardsToPlayThisTurn;
    public bool CanPlayACard =>cardsToPlayThisTurn > 0;
    
    List<CardData> collection = new List<CardData>();
    
    public CardZone hand;
    public CardZone inPlay;
    public CardZone graveyard;
    public CardPlayer opponent;

    public static readonly List<string> CpuTypes = new List<string>
    {
        "Basic",
        "Competitive",
        "Airhead"
    };
    

    public CardPlayer(CardPlayerData data)
    {
        collection = data.collection;
        name = data.name;
        
        //randomize 
        cpuType = CpuTypes[UnityEngine.Random.Range(0, CpuTypes.Count)];
    }

    public static string GetRandomCpuTypes()
    {
        int index = UnityEngine.Random.Range(0, CpuTypes.Count);
        return null;
    }

    public void SetLife(int value)
    {
        life = value;
    }
    
    public void ChangeLife(int delta)
    {
        life += delta;
    }
    
    public void SetCardsToPlayThisTurn(int value)
    {
        cardsToPlayThisTurn = value;
    }
    
    public void ChangeCardsToPlayThisTurn(int delta)
    {
        cardsToPlayThisTurn += delta;
    }

    public async Task<Queue<List<CardData>>> CreateRandomDecks(int numDecks, int cardsPerDeck)
    {
        if (numDecks * cardsPerDeck > collection.Count) Debug.Log("not enough cards to make decks!");
        
        List<CardData> shuffled = new List<CardData>(collection);
        shuffled = shuffled.OrderBy(i => Guid.NewGuid()).ToList();
        
        Queue<List<CardData>> decks = new Queue<List<CardData>>();
        for (int i = 0; i < numDecks; i++)
        {
            List<CardData> deck = new List<CardData>();
            for (int j = 0; j < cardsPerDeck; j++)
            {
                deck.Add(shuffled[i * cardsPerDeck + j]);
            }
            decks.Enqueue(deck);
        }
        await Awaitable.WaitForSecondsAsync(1f);
        return decks;
    }

    public virtual async Task<Queue<List<CardData>>> CreateDecks(int numDecks, int cardsPerDeck)
    {
        //TODO: make real choices
        return await CreateRandomDecks(numDecks, cardsPerDeck);
    }
    
    public static void SetOpponents(CardPlayer a, CardPlayer b)
    {
        a.opponent = b;
        b.opponent = a;
    }

    public async Task<Ability> Choose(String question, List<String> options, List<Ability> results, EffectContext effectContext)
    {
        //TODO : let players actually choose
        await Task.Delay(1000);
        return results[0];
    }

    public async Task<List<Card>> ChooseCardInPlay(String instruction = null)
    {
        //todo: real choice
        List<Card> options = inPlay.cards.Concat(opponent.inPlay.cards).ToList();
        if (options.Count<1) return new List<Card>();
        return await ChooseUpToXCardsFromList(1, options, instruction);
    }
    
    public async Task<List<Card>> ChooseCardInHand(String instruction = null)
    {
        //todo: real choice
        List<Card> options = hand.cards;
        if (options.Count<1) return new List<Card>();
        return await ChooseUpToXCardsFromList(1, options, instruction);
    }

    public async Task<List<Card>> ChooseCardsFromList(List<Card> cards, String instruction = null)
    {
        if(cards.Count<1) return new List<Card>();
        //todo: real choice
        return await ChooseUpToXCardsFromList(cards.Count, cards,instruction);
        return cards;
    }
    
    public virtual async Task<List<Card>> ChooseUpToXCardsFromList(int x, List<Card> cards,String instruction = null)
    {
        if(cards.Count<1) return new List<Card>();
        //todo: real choice
        await Awaitable.WaitForSecondsAsync(1f);
        return cards.GetRange(0,x);
    }

    public virtual async Task<Card> HighlightFromList(List<Card> cards)
    {
        return (await ChooseUpToXCardsFromList(1, cards))[0];
    }

    public virtual async Task<Dictionary<Card,Card>> AssignBlockers(List<Card> attackers, List<Card> defenders)
    {
        if (attackers.Count <1 || defenders.Count < 1) return new Dictionary<Card, Card>();
        Dictionary<Card, Card> blocks = new Dictionary<Card, Card>();
        
        foreach (Card blocker in defenders)
        {
            List<Card> EligibleAttackers = new List<Card>();
            foreach (Card attacker in attackers)
            {
                if(!(attacker.data.keywords.Contains(Keywords.TUNNEL)&&!blocker.data.keywords.Contains(Keywords.TUNNEL))) EligibleAttackers.Add(attacker);
            }
            
            List<Card> blockee = (await ChooseUpToXCardsFromList(1, EligibleAttackers));
            if (blockee!=null && blockee.Count>0)
            {
                if (blocks.ContainsKey(blocker))
                {
                    if (blocks[blocker] == blockee[0])
                    {
                        blocks.Remove(blocker);
                    }
                    else
                    {
                        blocks[blocker] = blockee[0];
                    }
                }
                else
                {
                    blocks.Add(blocker, blockee[0]);
                }
               
            }
        }
        return blocks;
    }
}

public class CardPlayerData
{
    public List<CardData> collection = new List<CardData>();
    public String name;
    public CardData[,] decks = new CardData[3, 4];
    
    

    public CardPlayerData(List<CardData> collection, String name = "Chuddy Default Player")
    {
        this.collection = collection;
        this.name = name;

        for (int i = 0; i < 6; i++)
        {
            collection.Add(CardDataLoader.GetCardData("Jonesey the Dog"));
            collection.Add(CardDataLoader.GetCardData("Hammond Banks"));
        }
        
        ConstructStarterDecks(decks);
    }

    private void ConstructStarterDecks(CardData[,] _decks)
    {
        for (int i = 0; i < _decks.GetLength(0); i++)
        {
            for (int j = 0; j < _decks.GetLength(1); j++)
            {
                _decks[i, j] = collection[i * 4 + j];
            }
        }
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Android;

public class CardPlayer
{
    //player stats
    public readonly String name;
    public CardData[][] decks;
    
    public List<Card> deck;
    public int life { get; private set; }
    private int cardsToPlayThisTurn;
    public bool CanPlayACard => cardsToPlayThisTurn > 0;
    
    public CardZone hand;
    public CardZone inPlay;
    public CardZone graveyard;
    public CardPlayer opponent;

    public override string ToString()
    {
        if(name!=null) return name;
        return base.ToString();
    }

    public virtual void SetupDialogueTriggerCallbacks(TriggerEventSystem triggerEventSystem) { }

    public CardPlayer(CardPlayerData data)
    {
        decks = data.decks;
        name = data.name;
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

    public Queue<List<CardData>> CreateDecks(int numDecks, int cardsPerDeck)
    {
        Queue < List < CardData >> newdecks = new Queue<List<CardData>>();
        List<CardData> collection = new List<CardData>();
        for(int i = 0; i < 3; i++ )
        {
            for (int j = 0; j < 4; j++)
            {
                collection.Add(decks[i][j]);
            }
        }
        for(int i = 0; i < numDecks; i++ )
        {
            List<CardData> newDeck = new List<CardData>();
            for (int j = 0; j < cardsPerDeck; j++)
            {
                newDeck.Add(collection[i*4+j]);
            }
            newdecks.Enqueue(newDeck);
        }
        return newdecks;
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
        List<Card> options = inPlay.cards.Concat(opponent.inPlay.cards).ToList();
        if (options.Count<1) return new List<Card>();
        return await ChooseUpToXCardsFromList(1, options, instruction);
    }
    
    public async Task<List<Card>> ChooseUpToXCardsInPlay(int amount, String instruction = null)
    {
        List<Card> options = inPlay.cards.Concat(opponent.inPlay.cards).ToList();
        if (options.Count<1) return new List<Card>();
        return await ChooseUpToXCardsFromList(amount, options, instruction);
    }
    
    public async Task<List<Card>> ChooseCardInHand(String instruction = null)
    {
        List<Card> options = hand.cards;
        if (options.Count<1) return new List<Card>();
        return await ChooseUpToXCardsFromList(1, options, instruction);
    }

    public async Task<List<Card>> ChooseCardsFromList(List<Card> cards, String instruction = null)
    {
        if(cards.Count<1) return new List<Card>();
        return await ChooseUpToXCardsFromList(cards.Count, cards,instruction);
    }
    
    public virtual async Task<List<Card>> ChooseUpToXCardsFromList(int x, List<Card> cards,String instruction = null)
    {
        if(cards.Count<1) return new List<Card>();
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
                if(!(attacker.HasKeyword(Keywords.TUNNEL)&&!blocker.HasKeyword(Keywords.TUNNEL))) EligibleAttackers.Add(attacker);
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
    public String name;
    public CardData[][] decks;


    public CardPlayerData(CardData[][] decks, String name = "Opponent")
    {
        this.decks = decks;
        this.name = name;
    }
}
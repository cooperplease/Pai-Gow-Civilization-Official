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
        if (instruction != null && instruction == "Choose Attackers")
        {
            return await GetBestAttackers(cards);
        }
        if(cards.Count<1) return new List<Card>();
        await Awaitable.WaitForSecondsAsync(1f);
        return cards.GetRange(0,x);
    }

    public virtual async Task<Card> HighlightFromList(List<Card> cards)
    {
        return (await ChooseUpToXCardsFromList(1, cards))[0];
    }

    private int CardValue(Card c)
    {
        return c.Power + c.Toughness + c.Keywords.Count();
    }
    
    private int ScoreBlock(List<Card> blockers, Card attacker)
    {
        int damage = 0;
        foreach (Card blocker in blockers) damage += blocker.Power;
        bool kills = damage >= attacker.Toughness;
        int lost = 0;
        int remainingPower = attacker.Power;
        foreach (Card blocker in blockers)
        {
            if (remainingPower >= blocker.Toughness)
            {
                remainingPower -= blocker.Toughness;
                lost+=CardValue(blocker);
            }
        }
        int score;
        if (kills && lost == 0) score = 100 + CardValue(attacker);
        else if (kills) score = CardValue(attacker) - lost;
        else if (lost == 0) score = 10;
        else score = -lost;

        return score - (blockers.Count - 1) * 2;
    }

    public bool CanBlock(Card blocker, Card attacker)
    {
        return !(attacker.HasKeyword(Keywords.TUNNEL) && !blocker.HasKeyword(Keywords.TUNNEL));
    }

    public virtual async Task<List<Card>> GetBestAttackers(List<Card> attackers)
    {
        List<Card> bestSubset = new List<Card>();
        int bestScore = 0;

        if (attackers.Count < 1) return bestSubset;
        
        List<Card> untapped = new List<Card>();
        for (int i = 0; i < opponent.inPlay.cards.Count; i++)
        {
            Card card = opponent.inPlay.cards[i];
            if (!card.state.tapped) untapped.Add(card);
        }

        int subsetCount = 1 << attackers.Count;
        for (int mask = 1; mask < subsetCount; mask++)
        {
            List<Card> subset = new List<Card>();
            for (int i = 0; i < attackers.Count; i++)
            {
                if ((mask & (1 << i)) != 0) subset.Add(attackers[i]);
            }
            int score = await ScoreAttack(subset, untapped, opponent.life);
            if (score > bestScore)
            {
                bestScore = score;
                bestSubset = subset;
            }
        }
        return bestSubset;
    }
    
    private async Task<int> ScoreAttack(List<Card> attacking, List<Card> untappedDefenders, int opponentLife)
    {
        Dictionary<Card, Card> blocks = await PickBlocks(attacking, untappedDefenders, opponentLife);

        int score = 0;
        int damage = 0;

        for (int i = 0; i < attacking.Count; i++)
        {
            Card attacker = attacking[i];
            List<Card> blockers = GetBlockersOf(attacker, blocks);
            
            if (blockers.Count == 0)
            {
                damage += attacker.Power;
                continue;
            }
            
            int blockerPower = 0;
            for (int j = 0; j < blockers.Count; j++)
            {
                blockerPower += blockers[j].Power;
            }
            if (blockerPower >= attacker.Toughness) score -= CardValue(attacker);
            
            score += EstimateLosses(blockers, attacker);
        }
        
        if (damage >= opponentLife) return 1000 + damage;

        score += damage * 2;
        return score;
    }
    
    private int EstimateLosses(List<Card> blockers, Card attacker)
    {
        List<Card> sorted = new List<Card>(blockers);

        for (int i = 1; i < sorted.Count; i++)
        {
            Card current = sorted[i];
            int j = i - 1;
            while (j >= 0 && CardValue(sorted[j]) < CardValue(current))
            {
                sorted[j + 1] = sorted[j];
                j--;
            }
            sorted[j + 1] = current;
        }

        int remaining = attacker.Power;
        int lost = 0;
        for (int i = 0; i < sorted.Count; i++)
        {
            if (remaining >= sorted[i].Toughness)
            {
                remaining -= sorted[i].Toughness;
                lost += CardValue(sorted[i]);
            }
        }
        return lost;
    }

    private List<Card> GetBlockersOf(Card attacker, Dictionary<Card, Card> blocks)
    {
        List<Card> result = new List<Card>();
        foreach (KeyValuePair<Card, Card> pair in blocks)
        {
            if (pair.Value == attacker) result.Add(pair.Key);
        }
        return result;
    }

    public virtual async Task<Dictionary<Card, Card>> PickBlocks(List<Card> attackers, List<Card> defenders, int lifeTotal)
    {
        Dictionary<Card, Card> blocks = new Dictionary<Card, Card>();
        if (attackers.Count < 1 || defenders.Count < 1) return blocks;

        List<(List<Card> blockers, Card attacker, int score)> options = new List<(List<Card> blockers, Card attacker, int score)>();

        foreach (Card attacker in attackers)
        {
            List<Card> legalBlockers = new List<Card>();
            foreach (Card blocker in defenders)
            {
                if (CanBlock(blocker, attacker)) legalBlockers.Add(blocker);
            }
            foreach (Card blocker in legalBlockers)
            {
                List<Card> group = new List<Card>();
                group.Add(blocker);
                options.Add((group, attacker, ScoreBlock(group, attacker)));
            }
            for (int i = 0; i < legalBlockers.Count; i++)
            {
                for (int j = i + 1; j < legalBlockers.Count; j++)
                {
                    Card a = legalBlockers[i];
                    Card b = legalBlockers[j];

                    if (a.Power >= attacker.Toughness || b.Power >= attacker.Toughness) continue;
                    if (a.Power + b.Power < attacker.Toughness) continue;

                    List<Card> group = new List<Card>();
                    group.Add(a);
                    group.Add(b);
                    options.Add((group, attacker, ScoreBlock(group, attacker)));
                }
            }
        }
        for (int i = 1; i < options.Count; i++)
        {
            var current = options[i];
            int j = i - 1;
            while (j >= 0 && options[j].score < current.score)
            {
                options[j + 1] = options[j];
                j--;
            }
            options[j + 1] = current;
        }
        for (int i = 0; i < options.Count; i++)
        {
            var option = options[i];
            if (option.score <= 0) break;
            if (blocks.ContainsValue(option.attacker)) continue;

            bool anyBlockerUsed = false;
            for (int j = 0; j < option.blockers.Count; j++)
            {
                if (blocks.ContainsKey(option.blockers[j]))
                {
                    anyBlockerUsed = true;
                    break;
                }
            }
            if (anyBlockerUsed) continue;

            for (int j = 0; j < option.blockers.Count; j++)
            {
                blocks[option.blockers[j]] = option.attacker;
            }
        }
        int unblocked = 0;
        for (int i = 0; i < attackers.Count; i++)
        {
            if (!blocks.ContainsValue(attackers[i])) unblocked += attackers[i].Power;
        }

        if (unblocked >= lifeTotal)
        {
            List<Card> threats = new List<Card>();
            for (int i = 0; i < attackers.Count; i++)
            {
                if (!blocks.ContainsValue(attackers[i])) threats.Add(attackers[i]);
            }
            for (int i = 1; i < threats.Count; i++)
            {
                Card current = threats[i];
                int j = i - 1;
                while (j >= 0 && threats[j].Power < current.Power)
                {
                    threats[j + 1] = threats[j];
                    j--;
                }
                threats[j + 1] = current;
            }

            for (int i = 0; i < threats.Count; i++)
            {
                if (unblocked < lifeTotal) break;
                Card threat = threats[i];

                for (int j = 0; j < defenders.Count; j++)
                {
                    Card defender = defenders[j];
                    if (blocks.ContainsKey(defender)) continue;
                    if (!CanBlock(defender, threat)) continue;

                    blocks[defender] = threat;
                    unblocked -= threat.Power;
                    break;
                }
            }
        }

        return blocks;
    }

    public virtual async Task<Dictionary<Card, Card>> AssignBlockers(List<Card> attackers, List<Card> defenders)
    {
        return await PickBlocks(attackers, defenders, life);
    }

    public virtual async Task<Dictionary<Card,Card>> AssignBlockersOld(List<Card> attackers, List<Card> defenders)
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
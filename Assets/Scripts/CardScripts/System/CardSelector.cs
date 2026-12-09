using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public abstract class CardSelector
{
    abstract public Task<List<Card>> Resolve(EffectContext context);
}

public class AnyCardInMyHand : CardSelector
{
    private PlayerSelector playerSelector;
    private String instruction;
    public AnyCardInMyHand(PlayerSelector player,  String instruction = null)
    {
        playerSelector = player;
        this.instruction = instruction;
    }
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = playerSelector.Resolve(source)[0];

        if (player == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }

        return await player.ChooseCardInHand(instruction);
    }
}

public class AnyCardInPlay : CardSelector
{
    private String instruction;
    public AnyCardInPlay( String instruction = null)
    {
        this.instruction = instruction;
    }
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = source.controller;

        if (player == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }

        return await player.ChooseCardInPlay(instruction);
    }
}

public class AnyXCardsInPlay : CardSelector
{
    private String instruction;
    private int amount;
    public AnyXCardsInPlay( int amount, String instruction = null)
    {
        this.amount = amount;
        this.instruction = instruction;
    }
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = source.controller;

        if (player == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }

        return await player.ChooseUpToXCardsInPlay(amount, instruction);
    }
}

public class AnyCardInMyHandWithFlash : CardSelector
{
    private PlayerSelector playerSelector;
    private String instruction;
    public AnyCardInMyHandWithFlash(PlayerSelector player,  String instruction = null)
    {
        playerSelector = player;
        this.instruction = instruction;
    }
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = playerSelector.Resolve(source)[0];

        if (player == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }
        List<Card> options = new List<Card>();
        foreach (Card card in player.hand.cards)
        {
            if (card.HasKeyword(Keywords.FLASH))
            {
                options.Add(card);
            }
        }
        return await player.ChooseUpToXCardsFromList(1,options,instruction);
    }
}

public class AllPlayersCardsInPlay : CardSelector
{
    private PlayerSelector _selector;
    public AllPlayersCardsInPlay(PlayerSelector selector)
    {
        _selector = selector;
    }
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        List<CardPlayer> players = _selector.Resolve(source);

        if (players == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }
        List<Card> cards =  new List<Card>();

        foreach (CardPlayer player in players)
        {
            cards.AddRange(player.inPlay.cards);
        }
        return cards;
    }
}

public class AllMyCardsInPlay : CardSelector
{
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = source.controller;

        if (player == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }
        List<Card> cards =  new List<Card>();
        cards.AddRange(player.inPlay.cards);
        
        return cards;
    }
}

public class AllCardsInPlay : CardSelector
{
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = source.roundManager.activePlayer;
        return player.inPlay.cards.Concat(player.opponent.inPlay.cards).ToList();
    }
}

public class ChooseAttackers : CardSelector
{
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        CardPlayer player = source.roundManager.activePlayer;

        if (player == null)
        {
            Debug.Log("no valid player");
            return new List<Card>();
        }
        List<Card> options = new List<Card>();
        foreach (Card card in player.inPlay.cards)
        {
            if(!card.state.tapped &&(!card.state.summoningSick || card.HasKeyword(Keywords.QUICK)))
            {
                options.Add(card);
            }
        }
        List<Card> result = await player.ChooseCardsFromList(options, "Choose Attackers");
        return result;
    }
}

public class ThisCard : CardSelector
{
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        if (source.cardSource != null)
        {
            return new List<Card>() { source.cardSource };
        }
        else
        {
            return new List<Card>();
        }
    }
}

public class BlockedCard : CardSelector
{
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        if (source.cardSource != null)
        {
            return new List<Card>() { source.cardSource.state.blockingTarget };
        }
        else
        {
            return new List<Card>();
        }
    }
}

public class AttackingCard : CardSelector
{
    string instruction;
    public AttackingCard(string instructions = null)
    {
        this.instruction = instructions;
    }
    
    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        List<Card> options = new List<Card>();
        CardPlayer player = source.controller;
        foreach (Card card in source.roundManager.activePlayer.inPlay.cards)
        {
            if (card.state.declaredAttacker)
            {
                options.Add(card);
            }
        }
        List<Card> result = await player.ChooseUpToXCardsFromList(1,options, instruction);
        return result;
        
    }
}

public class CardTakingDamage : CardSelector
{
    public override async Task<List<Card>> Resolve(EffectContext context)
    {
        if (context.gameEvent.takingDamage != null) return new List<Card> { context.gameEvent.takingDamage };
        else return new List<Card>();
        
    }
}

public class PreselectedCard : CardSelector
{
    Card card;
    public PreselectedCard(Card card)
    {
        this.card = card;
    }

    public override async Task<List<Card>> Resolve(EffectContext source)
    {
        if (card != null) return new List<Card>() { card };
        else return new List<Card>();
    }
    
    public List<Card> Resolve()
    {
        if (card != null) return new List<Card>() { card };
        else return new List<Card>();
    }
    
}


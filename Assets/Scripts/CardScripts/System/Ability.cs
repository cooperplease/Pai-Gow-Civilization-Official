using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public abstract class Ability
{
    abstract public void Activate(EffectContext context);
    abstract public Task<bool> PutOnStack(EffectContext context);
}

public class ChangeLife : Ability
{
    int delta;
    PlayerSelector selector;
    List<CardPlayer> players;

    public ChangeLife(PlayerSelector selector, int delta)
    {
        this.delta = delta;
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    { 
        players = selector.Resolve(context);
        if (players.Count >= 1)
        {
            return true;
        }
        return false;
    }

    public override void Activate(EffectContext context)
    {
        foreach (CardPlayer player in players)
        {
            if (player != null)
            {
                context.roundManager.ChangeLife(player,delta);
            }
        }
    }
}

public class PlayCard : Ability
{
    CardSelector selector;
    PlayerSelector selectorPlayer;
    Card card;
    private CardPlayer player;
    
    public PlayCard(CardSelector selector, PlayerSelector playerSelector)
    {
        this.selector = selector;
        this.selectorPlayer = playerSelector;
    }
    
    public override async Task<bool> PutOnStack(EffectContext context)
    {
        List<CardPlayer> players = selectorPlayer.Resolve(context);
        if (players.Count >= 1) player = players[0];
        else return false;
        
        if(!player.CanPlayACard) return false;
        
        List<Card> cards = await selector.Resolve(context);
        if(cards.Count>0) card = cards[0];
        else return false;
        
        player.ChangeCardsToPlayThisTurn(-1);
        if(card.HasKeyword(Keywords.GOAGAIN)) player.ChangeCardsToPlayThisTurn(1);
        context.roundManager.MoveCard(card, context.roundManager.StackZone);
        return true;
    }

    public override string ToString()
    {
        if(card!=null && player!=null) return player.ToString()+" playing "+ card.ToString();
        else return base.ToString();
    }

    public override void Activate(EffectContext context)
    {
        if (card != null && player != null)
        {
            context.roundManager.PlayCards(player,new List<Card>(){card});
        }
        else
        {
            context.roundManager.PlayCards(player,new List<Card>(){card});
        }
    }
}

public class Tap : Ability
{
    CardSelector selector;
    List<Card> cards;

    public Tap(CardSelector selector)
    {
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cards = await selector.Resolve(context);
        List<Card> untappedCards = new List<Card>();
        foreach (Card card in cards)
        {
            if(!card.state.tapped) untappedCards.Add(card);
        }
        cards = untappedCards;
        return cards.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        foreach (Card card in cards)
        {
            context.roundManager.TapCard(card);
        }
    }

    override public string ToString()
    {
        if (cards != null && cards.Count > 0)
        {
            string cardString = "";
            foreach (Card card in cards) cardString += card.ToString() + ", ";
            return " Tapping "+ cardString;
        }
        else
        {
            return base.ToString();
        }
    }
}

public class Untap : Ability
{
    CardSelector selector;
    List<Card> cards;

    public Untap(CardSelector selector)
    {
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cards = await selector.Resolve(context);
        List<Card> tappedCards = new List<Card>();
        foreach (Card card in cards)
        {
            if(card.state.tapped) tappedCards.Add(card);
        }
        cards = tappedCards;
        return cards.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        foreach (Card card in cards)
        {
            context.roundManager.UntapCard(card);
        }
    }
    override public string ToString()
    {
        if (cards != null && cards.Count > 0)
        {
            string cardString = "";
            foreach (Card card in cards) cardString += card.ToString() + ", ";
            return " Untapping "+ cardString;
        }
        else
        {
            return base.ToString();
        }
    }
}

public class DeclareAttacker : Ability
{
    CardSelector selector;
    List<Card> cards;

    public DeclareAttacker(CardSelector selector)
    {
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cards = await selector.Resolve(context);
        return cards.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        foreach (Card card in cards)
        {
            context.roundManager.DeclareAttacker(card);
        }
    }
}

public class EndstepReset : Ability
{
    CardSelector selector;
    List<Card> cards;

    public EndstepReset(CardSelector selector)
    {
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cards = await selector.Resolve(context);
        return cards.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        foreach (Card card in cards)
        {
            card.Endstep();
        }
    }
}

public class AssignBlockers : Ability
{
    private Dictionary<Card, Card> Blocks;
    public override async Task<bool> PutOnStack(EffectContext source)
    {
        Blocks = new Dictionary<Card,Card>();
        
        CardPlayer player = source.roundManager.activePlayer.opponent;
        List<Card> attackingCards = new List<Card>();
        foreach (Card card in player.opponent.inPlay.cards)
        {
            if(card.state.declaredAttacker) attackingCards.Add(card);
        }
        if(attackingCards.Count <= 0) return false;
        
        List<Card> potentialBlockers = new List<Card>();
        foreach (Card card in player.inPlay.cards)
        {
            if (!card.state.tapped)
            {   
                potentialBlockers.Add(card);
            }
        }
        Blocks = await player.AssignBlockers(attackingCards,potentialBlockers);
        return Blocks.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        foreach (Card card in Blocks.Keys)
        {
            if(card == null) continue;
            context.roundManager.AssignBlock(card,Blocks[card]);
        }
    }
}

public class IfSourceIsThisCard : Ability
{
    private Ability ifTrue;

    public IfSourceIsThisCard(Ability ifTrue)
    {
        this.ifTrue = ifTrue;
    }

    public override string ToString()
    {
        if (ifTrue != null) return ifTrue.ToString();
        return base.ToString();
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        if (context.eventCard != context.cardSource) return false;
        return await ifTrue.PutOnStack(context);
    }
    
    public override void Activate(EffectContext context)
    {
        ifTrue.Activate(context);
    }
}

public class IfToIsZone : Ability
{
    private Ability ifTrue;
    private CardZone.ZoneType zoneType;
    public IfToIsZone( CardZone.ZoneType zoneType,  Ability ifTrue)
    {
        this.ifTrue = ifTrue;
        this.zoneType = zoneType;
    }

    public override string ToString()
    {
        if (ifTrue != null) return ifTrue.ToString();
        return base.ToString();
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        if (context.gameEvent.to.zoneType != zoneType) return false;
        return await ifTrue.PutOnStack(context);
    }
    
    public override void Activate(EffectContext context)
    {
        ifTrue.Activate(context);
    }
}

public class GiveCounters : Ability
{
    public int delta;
    public CardSelector selector;
    public List<Card> cards;
    public GiveCounters(int delta, CardSelector selector)
    {
        this.delta = delta;
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cards = await selector.Resolve(context);
        return cards.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        context.roundManager.GiveCounters(delta, cards);
    }

    public override string ToString()
    {
        string cardNames = new string("");
        
        foreach (Card card in cards) cardNames+=(card.ToString()+ " ");
        
        string sign = delta < 0 ? "" : "+";
        if(cards != null) return "Give "  + sign+delta+"/"+sign+delta + " to " + cardNames;
            else return base.ToString();
    }
}

public class Conditional : Ability
{
    Condition test;
    Ability ifTrue;

    public Conditional(Condition test, Ability ifTrue)
    {
        this.test = test;
        this.ifTrue = ifTrue;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        if(!await test.Activate(context))return false;
        return await ifTrue.PutOnStack(context);
    }
    
    public override void Activate(EffectContext context)
    {
        ifTrue.Activate(context);
    }
    public  override string ToString()
    {
        if (ifTrue != null) return ifTrue.ToString();
        return base.ToString();
    }
}
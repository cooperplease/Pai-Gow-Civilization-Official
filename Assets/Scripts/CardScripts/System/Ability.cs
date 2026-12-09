using System.Collections.Generic;
using System.Linq;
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

public class DealDamageToCard : Ability
{
    CardSelector selector;
    List<Card> cards;
    private int amount;
    
    public DealDamageToCard(int amount, CardSelector selector)
    {
        this.selector = selector;
        this.amount = amount;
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
            context.roundManager.DealDamage(new RoundManager.DamageData(context.cardSource,card,null,amount));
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

public class IfFromIsZone : Ability
{
    private Ability ifTrue;
    private CardZone.ZoneType zoneType;
    public IfFromIsZone( CardZone.ZoneType zoneType,  Ability ifTrue)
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
        if (context.gameEvent.from.zoneType != zoneType) return false;
        return await ifTrue.PutOnStack(context);
    }
    
    public override void Activate(EffectContext context)
    {
        ifTrue.Activate(context);
    }
}

public class IfBlockerIsThis : Ability
{
    private Ability ifTrue;
    public IfBlockerIsThis(Ability ifTrue)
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
        if (context.gameEvent.card != context.cardSource) return false;
        return await ifTrue.PutOnStack(context);
    }
    
    public override void Activate(EffectContext context)
    {
        ifTrue.Activate(context);
    }
}

public class IfDamageDealerIsThis : Ability
{
    private Ability ifTrue;
    public IfDamageDealerIsThis(Ability ifTrue)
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
        if (context.gameEvent.dealingDamage != context.cardSource) return false;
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
        if(cards==null) return base.ToString();
        string cardNames = new string("");
        
        foreach (Card card in cards) cardNames+=(card.ToString()+ " ");
        
        string sign = delta < 0 ? "" : "+";
        return "Give "  + sign+delta+"/"+sign+delta + " to " + cardNames;
    }
}

public class DestroyCard : Ability
{
    public CardSelector selector;
    public List<Card> cards;
    public DestroyCard( CardSelector selector)
    {
        this.selector = selector;
    }

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cards = await selector.Resolve(context);
        List<Card> destroyedCards = new List<Card>();
        foreach (Card card in cards) if(!card.HasKeyword(Keywords.INDESTRUCTABLE)) destroyedCards.Add(card);
        cards = destroyedCards;
        return cards.Count > 0;
    }

    public override void Activate(EffectContext context)
    {
        context.roundManager.KillCards(cards);
    }

    public override string ToString()
    {
        if(cards==null) return base.ToString();
        string cardNames = new string("");
        foreach (Card card in cards) cardNames+=(card.ToString()+ " ");
        
        return "Destroy " + cardNames;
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

public abstract class Guard : Ability
{
    protected readonly Ability ifTrue;

    protected Guard(Ability ifTrue)
    {
        this.ifTrue = ifTrue;
    }

    protected abstract bool Test(EffectContext context);

    public override async Task<bool> PutOnStack(EffectContext context)
    {
        if (!Test(context)) return false;
        return await ifTrue.PutOnStack(context);
    }

    public override void Activate(EffectContext context)
    {
        ifTrue.Activate(context);
    }

    public override string ToString()
    {
        return ifTrue != null ? ifTrue.ToString() : base.ToString();
    }
}

public class IfSourceIsNotThisCard : Guard
{
    public IfSourceIsNotThisCard(Ability ifTrue) : base(ifTrue) { }

    protected override bool Test(EffectContext context)
    {
        return context.eventCard != context.cardSource;
    }
}

public class IfSourceInPlay : Guard
{
    public IfSourceInPlay(Ability ifTrue) : base(ifTrue) { }
 
    protected override bool Test(EffectContext context)
    {
        Card source = context.cardSource;
        return source != null && source.state.owner != null && source.state.owner.inPlay.cards.Contains(source);
    }
}

public class IfEventCardIsMine : Guard
{
    public IfEventCardIsMine(Ability ifTrue) : base(ifTrue) { }
 
    protected override bool Test(EffectContext context)
    {
        return context.eventCard != null
               && context.cardSource != null
               && context.eventCard.state.owner == context.cardSource.state.owner;
    }
}

public class IfEventCardHasKeyword : Guard
{
    Keywords keyword;
    public IfEventCardHasKeyword(Ability ifTrue, Keywords keyword) : base(ifTrue)
    {
        this.keyword = keyword;
    }
 
    protected override bool Test(EffectContext context)
    {
        return context.eventCard.HasKeyword(keyword);
    }
}

public class IfNoOtherCardsControlled : Guard
{
    public IfNoOtherCardsControlled(Ability ifTrue) : base(ifTrue) { }
 
    protected override bool Test(EffectContext context)
    {
        Card source = context.cardSource;
        return !source.state.owner.inPlay.cards.Any(c => c != source);
    }
}

public class IfControlMoreCardsThanOpponent : Guard
{
    public IfControlMoreCardsThanOpponent(Ability ifTrue) : base(ifTrue)
    {
    }

    protected override bool Test(EffectContext context)
    {
        CardPlayer player = context.cardSource.state.owner;
        return (player.inPlay.cards.Count() > player.opponent.inPlay.cards.Count());
    }
}

public class IfEventCardIsOpponents : Guard
{
    public IfEventCardIsOpponents(Ability ifTrue) : base(ifTrue) { }

    protected override bool Test(EffectContext context)
    {
        return context.eventCard != null
               && context.cardSource != null
               && context.eventCard.state.owner != context.cardSource.state.owner;
    }
}

public class ReturnToHand : Ability
{
    private readonly CardSelector selector;
    private readonly CardZone.ZoneType fromZone;
    private List<Card> cards;
 
    public ReturnToHand(CardSelector selector, CardZone.ZoneType fromZone = CardZone.ZoneType.INPLAY)
    {
        this.selector = selector;
        this.fromZone = fromZone;
    }
 
    public override async Task<bool> PutOnStack(EffectContext context)
    {
        List<Card> chosen = await selector.Resolve(context);
        cards = chosen.Where(c => (c.state.zone.zoneType == fromZone)).ToList();
        return cards.Count > 0;
    }
 
    public override void Activate(EffectContext context)
    {
        foreach (Card card in cards.ToList())
        {
            if (card.state.zone.zoneType == fromZone) context.roundManager.ReturnCardToHand(card);
        }
    }
 
    public override string ToString()
    {
        if (cards == null || cards.Count == 0) return base.ToString();
        return "Return " + string.Join(", ", cards.Select(c => c.ToString())) + " to hand";
    }
}

public class ReturnAllGraveyardCardsToHands : Ability
{
    private static List<Card> GraveyardCards(EffectContext context)
    {
        CardPlayer me = context.cardSource.state.owner;
        List<Card> all = new List<Card>();
        all.AddRange(me.graveyard.cards);
        all.AddRange(me.opponent.graveyard.cards);
        return all;
    }
 
    public override Task<bool> PutOnStack(EffectContext context)
    {
        return Task.FromResult(GraveyardCards(context).Count > 0);
    }
 
    public override void Activate(EffectContext context)
    {
        foreach (Card card in GraveyardCards(context))
        {
            context.roundManager.ReturnCardToHand(card);
        }
    }
}

public class DiscardCard : Ability
{
    private readonly CardSelector selector;
    private List<Card> cards;
 
    public DiscardCard(CardSelector selector)
    {
        this.selector = selector;
    }
 
    public override async Task<bool> PutOnStack(EffectContext context)
    {
        List<Card> chosen = await selector.Resolve(context);
        cards = chosen.Where(c => c.state.zone.zoneType==(CardZone.ZoneType.HAND)).ToList();
        return cards.Count > 0;
    }
 
    public override void Activate(EffectContext context)
    {
        foreach (Card card in cards.ToList())
        {
            if (card.state.zone.zoneType == (CardZone.ZoneType.HAND))
            {
                context.roundManager.MoveCard(card, card.state.owner.graveyard);
            }
        }
    }
}

public class CreateTokens : Ability
{
    private string cardName;
    private PlayerSelector player;
    private CardPlayer cardPlayer;

    public CreateTokens(string CardName, PlayerSelector player)
    {
        this.cardName = CardName;
        this.player = player;
    }
    
    public override async Task<bool> PutOnStack(EffectContext context)
    {
        cardPlayer = player.Resolve(context)[0];
        if(cardPlayer == null) return false;
        return true;
    }

    public override void Activate(EffectContext context)
    {
        context.roundManager.CreateToken(cardName, cardPlayer);
    }
    
    
}

public class SwapLifeTotalsWithOpponent : Ability
{
    public override Task<bool> PutOnStack(EffectContext context)
    {
        return Task.FromResult(true);
    }
 
    public override void Activate(EffectContext context)
    {
        CardPlayer me = context.cardSource.state.owner;
        CardPlayer them = me.opponent;
        int myLife = me.life;
        int theirLife = them.life;
 
        context.roundManager.ChangeLife(me, theirLife - myLife);
        context.roundManager.ChangeLife(them, myLife - theirLife);
    }
}

public class TapEventCard : Ability
{
    public override Task<bool> PutOnStack(EffectContext context)
    {
        return Task.FromResult(context.eventCard.state.zone.zoneType == (CardZone.ZoneType.INPLAY));
    }
 
    public override void Activate(EffectContext context)
    {
        Card card = context.eventCard;
        if (card.state.zone.zoneType==(CardZone.ZoneType.INPLAY)) context.roundManager.TapCard(card);
    }
}

public class IfMyTurn : Guard
{
    public IfMyTurn(Ability ifTrue) : base(ifTrue) { }

    protected override bool Test(EffectContext context)
    {
        return (context.controller == context.roundManager.activePlayer);
    }
}





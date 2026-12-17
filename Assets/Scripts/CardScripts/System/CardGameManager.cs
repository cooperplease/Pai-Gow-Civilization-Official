using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class CardGameManager
{
    private CardPlayer player1;
    private CardPlayer player2;
    
    int player1Score;
    int player2Score;
    
    CardPlayer firstPlayer;
    
    private int totalRounds = 3;
    private int numDecks = 3;
    private int cardsPerDeck = 4;
    
    PlayingAreaVisual playingArea;

    public CardGameManager(CardPlayer player1, CardPlayer player2, PlayingAreaVisual playingArea = null, int totalRounds = 3)
    {
        this.player1 = player1;
        this.player2 = player2;
        CardPlayer.SetOpponents(player1, player2);
        this.playingArea = playingArea;
        this.totalRounds = totalRounds;
    }

    public async Task<CardPlayer> StartGame()
    {
        if (playingArea != null)
        {
            playingArea.ShowGUI();
            playingArea.SetHumanLifeTotal(5);
            playingArea.SetCPULifeTotal(5);
        }
        
        player1Score = 0;
        player2Score = 0;
        
        Debug.Log("Starting game");
        
        //TODO: randomly choose starting player
        firstPlayer = player1;
        Debug.Log("First player chosen:  " + firstPlayer.name);
        
        Debug.Log("Making Decks");
        Queue<List<CardData>> player1Decks = player1.CreateDecks(numDecks, cardsPerDeck);
        Queue<List<CardData>> player2Decks = player2.CreateDecks(numDecks, cardsPerDeck);
        
        Debug.Log("Made decks");
        
        for (int i = 0; i < totalRounds; i++)
        {
            List<CardData> player1Deck = player1Decks.Dequeue();
            List<CardData> player2Deck = player2Decks.Dequeue();
            
            Debug.Log("Starting Round " + (i+1));
            RoundManager roundManager;
            if (playingArea != null)
            {
                roundManager = new RoundManager(player1, player2, firstPlayer, player1Deck, player2Deck, playingArea);
            }
            else
            {
                roundManager = new RoundManager(player1, player2, firstPlayer, player1Deck, player2Deck);
            }
            CardPlayer winner = await roundManager.StartRound();
            if (winner == null)
            {
                Debug.Log("Round "+(i+1)+" ends in draw");
                firstPlayer = firstPlayer.opponent;
            }
            else
            {
                if (winner == player1)
                {
                    player1Score += 1;
                }
                if (winner == player2)
                {
                    player2Score += 1;
                }
                Debug.Log("Round "+(i+1)+" Winner " + winner.name);
                firstPlayer = winner.opponent;
            }
            
            if (player1Score > totalRounds / 2)
            {
                break;
            }
            if (player2Score > totalRounds / 2)
            {
                break;
            }
        }

        while (!(player1Score > totalRounds / 2) && !(player2Score > totalRounds / 2))
        {
            Debug.Log("Tiebreaker");
            List<CardData> player1Deck =  player1.CreateDecks(1, 12).Dequeue();
            List<CardData> player2Deck =  player2.CreateDecks(1, 12).Dequeue();
            
            RoundManager roundManager;
            if (playingArea != null)
            {
                roundManager = new RoundManager(player1, player2, firstPlayer, player1Deck, player2Deck, playingArea);
            }
            else
            {
                roundManager = new RoundManager(player1, player2, firstPlayer, player1Deck, player2Deck);
            }
            CardPlayer winner = await roundManager.StartRound();
            if (winner != null)
            {
                if (winner == player1)
                {
                    player1Score += 100;
                }
                if (winner == player2)
                {
                    player2Score += 100;
                }
                break;
            }
        }
        Debug.Log("Game over");
        Debug.Log(player1.name+" Score: " + player1Score);
        Debug.Log(player2.name+" Score: " + player2Score);
        
        CardPlayer matchWinner = (player1Score > player2Score) ? player1 : player2;
        
        if (playingArea != null)
        {
            playingArea.HideGUI();
        }
        return matchWinner;
    }
}

public class RoundManager
{
    private int turnsWithoutLifeLost = 0;
    private int player1LifeAtTurnStart = 0;
    private int player2LifeAtTurnStart = 0;
    
    bool roundOver = false;
    CardPlayer winner;
    CardPlayer player1;
    CardPlayer player2;
    
    public CardPlayer activePlayer;
    
    List<CardData> player1Deck;
    List<CardData> player2Deck;
    
    public TriggerEventSystem triggerEventSystem { get; private set; }
    public Stack stack = new Stack();
    public CardZone StackZone;
    PlayingAreaVisual playingArea;
    
    public RoundManager(CardPlayer player1, CardPlayer player2, CardPlayer activePlayer, List<CardData> player1Deck, List <CardData> player2Deck, PlayingAreaVisual playingArea = null)
    {
        this.player1 = player1;
        this.player2 = player2;
        this.activePlayer = activePlayer;
        this.player1Deck = player1Deck;
        this.player2Deck = player2Deck;
        triggerEventSystem = new TriggerEventSystem(CheckStateBasedActions);
        player1.SetupDialogueTriggerCallbacks(triggerEventSystem);
        player2.SetupDialogueTriggerCallbacks(triggerEventSystem);
        this.playingArea = playingArea;
    }

    public async Task<CardPlayer> StartRound()
    {
        playingArea?.Reset();
        ReadyPlayers();
        player1.deck = CreateDeck(player1Deck,player1,player1.hand);
        player2.deck = CreateDeck(player2Deck,player2,player2.hand);
        player1.hand.AddCard(player1.deck);
        player2.hand.AddCard(player2.deck);
        foreach(Card card in player1.deck) card.RegisterTriggers(this);
        foreach(Card card in player2.deck) card.RegisterTriggers(this);
       
        triggerEventSystem.TriggerEvent(new GameEvent("RoundStart"));
        await Awaitable.WaitForSecondsAsync(.25f);
        while (true)
        {
            if (player2.life >= player2LifeAtTurnStart && player1.life >= player1LifeAtTurnStart)
            {
                turnsWithoutLifeLost++;
            } else turnsWithoutLifeLost = 0;

            if (turnsWithoutLifeLost >= 6)
            {
                winner = null;
                break;
            }
            triggerEventSystem.TriggerEvent(new GameEvent("TurnStart"));
            player1.SetCardsToPlayThisTurn(1);
            player2.SetCardsToPlayThisTurn(1);
            player1LifeAtTurnStart =  player1.life;
            player2LifeAtTurnStart =  player2.life;
            
            await PlayStep(Untap);
            await PlayStep(Upkeep);
            
            await PlayStep(PreCombat);
            
            await PlayStep(DeclareAttackers);
            await PlayStep(DeclareBlockers); 
            await PlayStep(Damage);

            await PlayStep(PostCombat);
            
            await PlayStep(Endstep);
            
            if (roundOver) break;
            
            activePlayer = activePlayer.opponent;
            //todo: draw condition!
        }
        foreach(Card card in player1.deck) card.UnregisterTriggers(this);
        foreach(Card card in player2.deck) card.UnregisterTriggers(this);
        if(winner == null ) triggerEventSystem.TriggerEvent(new GameEvent("Tie"));
        await Awaitable.WaitForSecondsAsync(.25f);
        return winner;
    }

    private bool resolvingStack = false;
    public async Task ResolveStack()
    {
        if (resolvingStack) return;
        resolvingStack = true;

        while (GameplayLock.CardGameResolutionLocked)
        {
            await Awaitable.WaitForSecondsAsync(.25f);
        }
        
        while (!roundOver)
        {
            Debug.Log("Resolve Stack");
            await CheckStateBasedActions();
            if (roundOver) break;

            if (triggerEventSystem.PendingObjects)
            {
                Debug.Log("adding events to stack");
                await triggerEventSystem.AddTriggersToStack(stack);
                continue;
            }
            if (stack.IsEmpty) break;
            
            int count = stack.Count;
            var top = stack.abilityToResolve;
            
            await InstantSpeed();
            await triggerEventSystem.AddTriggersToStack(stack);
            
            if (count != stack.Count || top != stack.abilityToResolve)
            {
                await Awaitable.WaitForSecondsAsync(.5f);
                continue;
            }
            stack.ResolveNextTrigger();
            await Awaitable.WaitForSecondsAsync(.5f);
        }
       resolvingStack = false;
    }

    public async Task PlayStep(Func<Task> step)
    {
        while (GameplayLock.CardGameResolutionLocked)
        {
            await Awaitable.WaitForSecondsAsync(.25f);
        }
        if(roundOver) return;
        await step();
        await ResolveStack();
        await Awaitable.NextFrameAsync();
    }

    public async Task CheckStateBasedActions()
    {
        bool x = true;
        while (x)
        {
            x = await KillCreaturesWithLethalDamage();
        }
        CheckIfRoundOver();
    }

    public async Task<bool> KillCreaturesWithLethalDamage()
    {
        List<Card> cards = new List<Card>();
        cards.AddRange(player1.inPlay.cards);
        cards.AddRange(player2.inPlay.cards);
        List<Card> cardsToKill = new List<Card>();
        foreach (Card card in cards)
        {
            if (card.Toughness<=0 && !card.HasKeyword(Keywords.INDESTRUCTABLE))
            {
                cardsToKill.Add(card);
            }
        }
        KillCards(cardsToKill);
        if (cardsToKill.Count == 0)
        {
            return false;
        }
        return true;
    }
    
    public void CheckIfRoundOver()
    {
        if (player1.life <= 0 || player2.life <= 0)
        {
            roundOver = true;
            if(player1.life > 0) winner = player1;
            else if (player2.life > 0) winner = player2;
            else winner = null;
            Debug.Log("round over");
        }
    }

    public void KillCard(Card card)
    {
        KillCards(new List<Card>() { card });
    }

    public void KillCards(List<Card> cards)
    {
        foreach (Card card in cards)
        {
            card.state.ResetForGraveyard();
            MoveCard(card,card.state.owner.graveyard);
        }
        foreach (Card card in cards)
        {
            triggerEventSystem.TriggerEvent(new GameEvent("CardDied", card));
        }
    }

    public void TapCard(Card card)
    {
        if (!card.state.tapped)
        {
            card.Tap();
            triggerEventSystem.TriggerEvent(new GameEvent("CardTap", card));
        }
    }

    public void CreateToken(String name, CardPlayer cardPlayer)
    {
        Card newCard = new Card(CardDataLoader.GetCardData(name), cardPlayer, cardPlayer.inPlay);
        newCard.RegisterTriggers(this);
        cardPlayer.inPlay.AddCard(new List<Card>{newCard});
        cardPlayer.deck.Add(newCard);
        if(playingArea) playingArea.SpawnCard(newCard);
        
    }
    
    public void UntapCard(Card card)
    {
        if (card.state.tapped)
        {
            card.Untap();
            triggerEventSystem.TriggerEvent(new GameEvent("CardUntap", card));
        }
    }
    
    public void GiveCounters(int delta, List<Card> cards)
    {
        foreach (Card card in cards)
        {
            card.state.AddCounters(delta);
        }
    }

    public void ReturnCardToHand(Card card)
    {
        MoveCard(card,card.state.owner.hand);
    }
    
    public void DeclareAttacker(Card card)
    {
        card.state.DeclareAttacker();
        triggerEventSystem.TriggerEvent(new  GameEvent("CardDeclaredAttacker", card));
        if(!card.HasKeyword(Keywords.VIGILANCE)) TapCard(card);
    }
    
    public void AssignBlock(Card blocker, Card attacker)
    {
        blocker.state.DeclareBlocker(attacker);
        triggerEventSystem.TriggerEvent(new  GameEvent("CardDeclaredBlocker", blocker));
        triggerEventSystem.TriggerEvent(new  GameEvent("CardDeclaredBlocked", attacker));
    }
    
    public void ChangeLife(CardPlayer player, int delta)
    {
        player.ChangeLife(delta);
        if (playingArea != null)
        {
            if (player is HumanCardPlayer)
            {
                playingArea.SetHumanLifeTotal(player.life);
            }
            else
            {
                playingArea.SetCPULifeTotal(player.life);
            }
        }
        ChangeLifeEvent(player, delta);
    }
 
    private void ChangeLifeEvent(CardPlayer player, int delta)
    {
        if (delta < 0)
        {
            triggerEventSystem.TriggerEvent(new GameEvent("PlayerLostLife", player, Math.Abs(delta)));
        }
        else if (delta > 0)
        {
            triggerEventSystem.TriggerEvent(new GameEvent("PlayerGainedLife", player, Math.Abs(delta)));
        }
        Debug.Log(player.name + " life changed by "  + delta + " life new life total: "+  player.life);
    }

    public void MoveCard(Card card, CardZone to)
    {
        CardZone oldZone = card.state.zone;
        CardZone.MoveCard(card, to);
        triggerEventSystem.TriggerEvent(new GameEvent("CardLeftZone", card, from: oldZone));
        triggerEventSystem.TriggerEvent(new GameEvent("CardEnteredZone", card, to: to));
        
        Debug.Log("move card: " + card +" to zone: " + to);
    }

    public void PlayCard(CardPlayer player, Card card)
    {
        PlayCards(player,new List<Card>{card});
    }
    
    public void PlayCards(CardPlayer player, List<Card> cards)
    {
        if (player is HumanCardPlayer) turnsWithoutLifeLost = 0;
        foreach (Card card in cards)
        {
            if (player == null)
            {
                Debug.Log("null player");
                return;
            }
            if (player.inPlay == null)
            {
                Debug.Log("null zone");
            }
            MoveCard(card, player.inPlay);
            triggerEventSystem.TriggerEvent(new GameEvent("PlayerPlayedCard", card, player));
        }
    }

    private async Task Untap()
    {
        TriggerData triggerData = new TriggerData("", new Untap(new AllPlayersCardsInPlay(new ActivePlayer())));
        triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        triggerEventSystem.TriggerEvent(new GameEvent("UntapStep"));
    }

    private async Task Upkeep()
    {
        triggerEventSystem.TriggerEvent(new GameEvent("UpkeepStep"));
    }

    private async Task PreCombat()
    {
        triggerEventSystem.TriggerEvent(new  GameEvent("PreCombatStep"));
        if(activePlayer.CanPlayACard)
        {
            TriggerData triggerData = new TriggerData("", new PlayCard(new AnyCardInMyHand(new ActivePlayer(), "Choose up to one card to play"), new ActivePlayer()));
            triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        }
    }

    private async Task DeclareAttackers()
    {
        TriggerData triggerData = new TriggerData("", new DeclareAttacker(new ChooseAttackers()));
        triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        triggerEventSystem.TriggerEvent(new  GameEvent("DeclareAttackersStep",activePlayer));
    }

    private async Task DeclareBlockers()
    {
        TriggerData triggerData = new TriggerData("", new AssignBlockers());
        triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        triggerEventSystem.TriggerEvent(new  GameEvent("DeclareBlockersStep",activePlayer));
    }

    public class DamageData
    {
        public readonly Card source;
        public readonly Card targetCard;
        public readonly CardPlayer targetPlayer;
        public readonly int amount;
 
        public DamageData(Card source, Card targetCard, CardPlayer targetPlayer, int amount)
        {
            this.source = source;
            this.targetCard = targetCard;
            this.targetPlayer = targetPlayer;
            this.amount = amount;
        }
    }

    public void DealDamage(DamageData damage)
    {
        if (damage.amount <= 0) return;
 
        if (damage.targetCard != null) damage.targetCard.TakeDamage(damage.amount);
        else damage.targetPlayer.ChangeLife(-damage.amount);
        if (playingArea != null && damage.targetPlayer != null)
        {
            if (damage.targetPlayer is HumanCardPlayer)
            {
                playingArea.SetHumanLifeTotal(damage.targetPlayer.life);
            }
            else
            {
                playingArea.SetCPULifeTotal(damage.targetPlayer.life);
            }
        }

        if (damage.targetCard != null && damage.source != null)
        {
            triggerEventSystem.TriggerEvent(new GameEvent("CardToCardDamage", damage.source, damage.targetCard, amount: damage.amount));
        }
        
        triggerEventSystem.TriggerEvent(new GameEvent("CardDealDamage", damage.source, damage.source.state.owner, amount: damage.amount));
        Debug.Log("card: "+damage.source.Name +" deals damage: "+ damage.amount);

        if (damage.targetCard != null)
        {
            triggerEventSystem.TriggerEvent(new GameEvent("CardTakeDamage", damage.targetCard, damage.targetCard.state.owner, amount: damage.amount));
            Debug.Log("card: "+damage.targetCard.Name +" takes damage: "+ damage.amount+ " new toughness: "+damage.targetCard.Toughness);
        }
        else
        {
            ChangeLifeEvent(damage.targetPlayer, -damage.amount);
        }
    }

    private async Task Damage()
    {
        triggerEventSystem.TriggerEvent(new GameEvent("DamageStep"));
        List<Card> attackers = new List<Card>();
        foreach (Card card in activePlayer.inPlay.cards)
        {
            if(card.state.declaredAttacker) attackers.Add(card);
        }
        List<Card> blockers = new List<Card>();
        foreach (Card card in activePlayer.opponent.inPlay.cards)
        {
            if(card.state.blockingTarget!=null) blockers.Add(card);
        }
        List<Card> unblockedAttackers = new List<Card>();
        Dictionary<Card,List<Card>> blocks = new Dictionary<Card,List<Card>>();
        foreach (Card attacker in attackers)
        {
            bool blocked = false;
            foreach (Card blocker in blockers)
            {
                if(blocker.state.blockingTarget == attacker)
                {
                    blocked = true;
                    if(blocks.ContainsKey(attacker)) blocks[attacker].Add(blocker);
                    else blocks.Add(attacker, new List<Card>(){blocker});
                }
            }
            if (!blocked) unblockedAttackers.Add(attacker);
        }
        
        List<DamageData> damageData = new List<DamageData>();

        foreach (Card attacker in blocks.Keys)
        {
            int totalPower = attacker.Power;
            int totalDealtByBlockers = 0;
            foreach (Card blocker in blocks[attacker])
            {
                if(totalDealtByBlockers >= attacker.Toughness&&!attacker.HasKeyword(Keywords.INDESTRUCTABLE))continue;
                int damageDealt = Math.Clamp(totalPower,0,Math.Max(0, blocker.Toughness));
                totalPower -= damageDealt;
                damageData.Add(new DamageData(attacker, blocker,null, damageDealt));
                damageData.Add(new DamageData(blocker, attacker, null, blocker.Power));
                totalDealtByBlockers += blocker.Power;
            }

            if (totalPower > 0 && attacker.HasKeyword(Keywords.POWERTHROUGH))
            {
                damageData.Add(new DamageData(attacker, null, activePlayer.opponent, totalPower));
            }
        }
        
        foreach (Card attacker in unblockedAttackers)
        {
            damageData.Add(new DamageData(attacker, null, activePlayer.opponent, attacker.Power));
        }

        foreach (DamageData damage in damageData)
        {
            if (damage.amount <= 0) continue;
 
            if (damage.targetCard != null) damage.targetCard.TakeDamage(damage.amount);
            else damage.targetPlayer.ChangeLife(-damage.amount);
            if (playingArea != null && damage.targetPlayer !=null)
            {
                if (damage.targetPlayer is HumanCardPlayer)
                {
                    playingArea.SetHumanLifeTotal(damage.targetPlayer.life);
                }
                else
                {
                    playingArea.SetCPULifeTotal(damage.targetPlayer.life);
                }
            }
            
        }
        
        foreach (DamageData damage in damageData)
        {
            if (damage.amount <= 0) continue;
            
            triggerEventSystem.TriggerEvent(new GameEvent("CardDealDamage", damage.source, damage.source.state.owner, amount: damage.amount));
            Debug.Log("card: "+damage.source.Name +" deals damage: "+ damage.amount);
 
            if (damage.targetCard != null)
            {
                triggerEventSystem.TriggerEvent(new GameEvent("CardTakeDamage", damage.targetCard, damage.targetCard.state.owner, amount: damage.amount));
                Debug.Log("card: "+damage.targetCard.Name +" takes damage: "+ damage.amount+ " new toughness: "+damage.targetCard.Toughness);
            }
            else
            {
                ChangeLifeEvent(damage.targetPlayer, -damage.amount);
            }
            if (damage.targetCard != null && damage.source != null)
            {
                triggerEventSystem.TriggerEvent(new GameEvent("CardToCardDamage", damage.source, damage.targetCard, amount: damage.amount));
            }
        }

        foreach (Card card in activePlayer.inPlay.cards.Concat(activePlayer.opponent.inPlay.cards).ToList())
        {
            card.state.EndCombat();
        }
    }
    
    private async Task PostCombat()
    {
        triggerEventSystem.TriggerEvent(new  GameEvent("PostCombatStep"));
        if (activePlayer.CanPlayACard)
        {
            TriggerData triggerData = new TriggerData("", new PlayCard(new AnyCardInMyHand(new ActivePlayer(), "Choose up to one card to play"), new ActivePlayer()));
            triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        }
    }

    private async Task InstantSpeed()
    {
        Debug.Log("Checking instant speed");
        if(activePlayer.opponent.CanPlayACard)
        {
            Debug.Log("checking instant speed for inactive player");
            TriggerData triggerData = new TriggerData("flash",
                new PlayCard(new AnyCardInMyHandWithFlash(new InctivePlayer(), "Choose up to one card to play in response to: " + stack.abilityToResolve),
                    new InctivePlayer()));
            triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        }
        if(activePlayer.CanPlayACard)
        {
            Debug.Log("checking instant speed for active player");
            /*
            TriggerData triggerData = new TriggerData("flash",
                new PlayCard(new AnyCardInMyHandWithFlash(new ActivePlayer(), "Choose a card to play in response to:" + stack.abilityToResolve),
                    new ActivePlayer()));
            triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
            triggerEventSystem.AddTriggersToStack(stack);
            await stack.ResolveNextTrigger();
            */
            TriggerData triggerData = new TriggerData("flash",
                new PlayCard(new AnyCardInMyHandWithFlash(new ActivePlayer(), "Choose up to one card to play in response to:" + stack.abilityToResolve),
                    new ActivePlayer()));
            triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        }
        
    }

    private async Task Endstep()
    {
        TriggerData triggerData = new TriggerData("", new EndstepReset(new AllCardsInPlay()));
        triggerEventSystem.AddPendingStackObject(new StackObject(new Trigger(triggerData,this),null));
        triggerEventSystem.TriggerEvent(new  GameEvent("EndStep"));
    }

    private List<Card> CreateDeck(List<CardData> cards, CardPlayer player, CardZone hand)
    {
        List<Card> deck = new List<Card>();
        foreach(CardData cardData in cards)
        {
            Card newCard = new Card(cardData, player, hand);
            deck.Add(newCard);

            if (playingArea != null)
            {
                playingArea.SpawnCard(newCard);
            }
        }
        return deck;
    }

    private void ReadyPlayers()
    {
        player1.SetLife(5);
        player2.SetLife(5);
        if (playingArea!=null)
        {
            CardZone hand1;
            if (player1 is CPUCardPlayer)
            {
                hand1 = new CardZone(CardZone.ZoneType.HAND,playingArea.player1Hand,false);
            }
            else
            {
                hand1 = new CardZone(CardZone.ZoneType.HAND,playingArea.player1Hand);
            }
            
            CardZone battlefield1 = new CardZone(CardZone.ZoneType.INPLAY,playingArea.player1Battlefield);
            CardZone graveyard1 = new CardZone(CardZone.ZoneType.GRAVEYARD,playingArea.player1Graveyard);
            player1.hand = hand1;
            player1.inPlay = battlefield1;
            player1.graveyard = graveyard1;

            CardZone hand2;
            if (player2 is CPUCardPlayer)
            {
                hand2 = new CardZone(CardZone.ZoneType.HAND,playingArea.player2Hand,false);
            }
            else
            {
                hand2 = new CardZone(CardZone.ZoneType.HAND,playingArea.player2Hand);
            }
            
            CardZone battlefield2 = new CardZone(CardZone.ZoneType.INPLAY,playingArea.player2Battlefield);
            CardZone graveyard2 = new CardZone(CardZone.ZoneType.GRAVEYARD,playingArea.player2Graveyard);
            player2.hand = hand2;
            player2.inPlay = battlefield2;
            player2.graveyard = graveyard2;
            
            StackZone = new CardZone(CardZone.ZoneType.STACK, playingArea.stack);
        }
        else
        {
            player1.hand = new CardZone(CardZone.ZoneType.HAND);
            player1.graveyard = new CardZone(CardZone.ZoneType.GRAVEYARD);
            player1.inPlay = new CardZone(CardZone.ZoneType.INPLAY);
            player2.hand = new CardZone(CardZone.ZoneType.HAND);
            player2.graveyard = new CardZone(CardZone.ZoneType.GRAVEYARD);
            player2.inPlay = new CardZone(CardZone.ZoneType.INPLAY);
            StackZone = new CardZone(CardZone.ZoneType.STACK);
        }
    }
}
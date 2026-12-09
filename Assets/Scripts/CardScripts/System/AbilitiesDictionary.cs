using System;
using System.Collections.Generic;

public static class Abilities
{
    static TriggerData OnEnter(Ability ability) => new TriggerData("CardEnteredZone", new IfSourceIsThisCard(new IfToIsZone(CardZone.ZoneType.INPLAY, ability)));
    static TriggerData OnDies(Ability ability) => new TriggerData("CardDied", new IfSourceIsThisCard(ability));
    static TriggerData OnAnyDies(Ability ability) => new TriggerData("CardDied", new IfSourceInPlay(ability));
    static TriggerData OnAnyEnters(Ability ability) => new TriggerData("CardEnteredZone", new IfSourceInPlay(new IfToIsZone(CardZone.ZoneType.INPLAY, ability)));
    static TriggerData OnMyUpkeep(Ability ability) => new TriggerData("UpkeepStep",new IfMyTurn(new IfSourceInPlay(ability)));
    
    public static Dictionary<String,List<TriggerData>> abilityDatabase = new Dictionary<String,List<TriggerData>>()
    {
    {"The Golden Camembert", new(){OnEnter(new GiveCounters(-1,new AllCardsInPlay()))}},
    {"Garbage Lid", new(){ OnDies(new ChangeLife(new Owner(), 1)) }},
    {"Hard-Shelled Clam", new(){ OnDies(new ChangeLife(new Owner(), 2)) }},
    {"Celebrity Chef", new(){ OnEnter(new ChangeLife(new Owner(), 3)) }},
    {"Wizard of Loneliness", new(){ OnEnter(new Tap(new AnyCardInPlay("Choose up to one card to tap."))) }},
    {"Sea-Floor Urchin", new(){ OnEnter(new Tap(new AnyCardInPlay("Choose up to one card to tap."))) }},
    {"Slowwalker", new(){ OnEnter(new Tap(new ThisCard())) }},
    {"Gifted Orator", new(){ OnEnter(new GiveCounters(1, new AllMyCardsInPlay()))}},
    {"Dedicated Field Medic", new(){ OnEnter(new GiveCounters(2, new AnyCardInPlay("Choose up to one card to give +2/+2."))) }},
    {"Charlie the Critic", new (){OnEnter(new DealDamageToCard(1,new AnyCardInPlay("Choose up to one card to deal 1 damage to.")))}},
    {"Pufferfish",new(){new TriggerData("CardDeclaredBlocker",new IfBlockerIsThis(new DealDamageToCard(1,new BlockedCard())))} },
    {"Spiteful Soldier",new(){OnDies(new DealDamageToCard(1,new AnyCardInPlay("Choose up to one card to deal 1 damage to.")))} },
    {"Curious Crustacean",new(){OnDies(new DealDamageToCard(1,new AllPlayersCardsInPlay(new Opponent())))} },
    {"Self-Taught Poison Brewer",new(){OnDies(new DestroyCard(new AnyCardInPlay("Choose up to one card to destroy.")))} },
    {"Hairpin Trap",new(){OnEnter(new DestroyCard(new AttackingCard("Choose up to one attacking card to destroy.")))} },
    {"Mean Mr. Monty",new(){new TriggerData("CardToCardDamage",new IfDamageDealerIsThis(new DestroyCard(new CardTakingDamage())))} },
    {"Curtains Coruntias", new(){ new TriggerData("CardDeclaredBlocker", new IfBlockerIsThis(new ChangeLife(new Opponent(), -1))) }},
    {"Le Gros Phoque", new(){ OnAnyDies(new GiveCounters(1, new ThisCard())) }},
    {"Deaner",new(){ OnAnyDies(new Tap(new AnyCardInPlay("Choose up to one creature to tap."))) }},
    {"Morgue Owner", new(){ OnAnyDies(new IfSourceIsNotThisCard(new ChangeLife(new Owner(), 1))) }},
    {"Cavalier Opportunist", new(){ OnAnyDies(new IfSourceIsNotThisCard(new GiveCounters(1, new ThisCard()))) }},
    {"Vengeful Understudy", new(){ OnAnyDies(new IfSourceIsNotThisCard(new IfEventCardIsMine(new GiveCounters(1, new ThisCard())))) }},
    {"Gener", new(){ OnAnyEnters(new GiveCounters(1, new ThisCard())) }},
    {"Lonely Lion", new(){ OnAnyEnters(new IfSourceIsNotThisCard(new IfEventCardIsMine(new ChangeLife(new Owner(), 1)))) }},
    {"The Doorman", new(){ OnAnyEnters(new IfEventCardIsOpponents(new TapEventCard())) }},
    {"Attentive Bloodhound", new(){ new TriggerData("CardDeclaredAttacker", new IfSourceIsThisCard(new ChangeLife(new Owner(), 1))) }},
    {"Woran Rood, Destroyer", new(){ new TriggerData("CardDeclaredBlocker", new IfBlockerIsThis(new ReturnToHand(new ThisCard()))) }},
    {"Rowan Wood, Builder", new(){ new TriggerData("CardDeclaredAttacker", new IfSourceIsThisCard(new ReturnToHand(new ThisCard()))) }},
    {"Corrupt Pailitician", new(){ OnEnter(new ReturnToHand(new AnyCardInPlay("Choose up to one card to return to its owner's hand."))) }},
    {"Curious Cat, Death-Defying", new(){ OnDies(new ReturnToHand(new ThisCard(), CardZone.ZoneType.GRAVEYARD)) }},
    {"Encore", new(){ OnEnter(new ReturnAllGraveyardCardsToHands()) }},
    {"Under the Wig", new(){ OnEnter(new DiscardCard(new AnyCardInMyHand(new Opponent(), "Choose a card to discard."))) }},
    {"Opening Number", new(){ OnEnter(new IfNoOtherCardsControlled(new ChangeLife(new Owner(), 1))), OnMyUpkeep(new IfNoOtherCardsControlled(new ChangeLife(new Owner(), 1))) }},
    {"Disappearing Trick", new(){ OnDies(new SwapLifeTotalsWithOpponent()) }},
    {"Lake-town Elitist", new(){ OnMyUpkeep(new IfControlMoreCardsThanOpponent(new ChangeLife(new Opponent(), -1))) }},
    {"The Big Blue", new(){ OnEnter(new ReturnToHand(new AnyXCardsInPlay(2,"Choose up to 2 cards to return to their owner's hands."))) }},
    {"Diva", new(){ OnEnter(new CreateTokens("Soldier",new Owner())) }},
    {"C.J. Prattle", new(){ OnEnter(new CreateTokens("Advisee",new Owner())) }},
    {"The Triplets", new(){ OnEnter(new CreateTokens("Triplet",new Owner())),OnEnter(new CreateTokens("Triplet",new Owner()))}},
    {"The Hive", new(){ OnMyUpkeep(new CreateTokens("Wasp",new Owner())) }},
    {"The Hydra", new(){ OnDies(new CreateTokens("The Hydra", new Owner())),OnDies(new CreateTokens("The Hydra", new Owner())) }},
    {"Shrewd Jewler", new(){ new TriggerData("PlayerPlayedCard", new IfSourceInPlay(new IfEventCardIsMine(new IfEventCardHasKeyword( new GiveCounters(1, new ThisCard()),Keywords.FLASH)))) }}
    };
}

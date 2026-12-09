using System;
using System.Collections.Generic;
using System.Linq;
using System.Resources;
using UnityEngine;

public enum Keywords { FLASH, QUICK, TUNNEL, VIGILANCE, INDESTRUCTABLE, POWERTHROUGH, GOAGAIN}
public enum FoilTreatment {REGULAR, FOIL, ULTRAFOIL}

public class CardData
{
    public readonly Sprite art;
    public readonly String name;
    public readonly String description;
    public readonly String flavorText;
    public readonly int power;
    public readonly int toughness;
    public readonly FoilTreatment foilTreatment;
    
    public readonly List<Keywords> keywords;
    public readonly List<TriggerData> abilities;
     
    public CardData(String name, String description, String flavorText, int power, int toughness, Sprite art, List<TriggerData> abilities = null, List<Keywords>  keywords = null)
    {
        this.art = art;
        this.name = name;
        this.description = description;
        this.flavorText = flavorText;
        this.power = power;
        this.toughness = toughness;
        if(abilities != null) this.abilities = abilities; else this.abilities = new List<TriggerData>();
        if(keywords!=null) this.keywords = keywords; else this.keywords = new List<Keywords>();
    }
}

public class CardState
{
    public bool tapped { get; private set; } = false;
    public bool visible = true;
    public bool summoningSick { get; private set; } = false;
    public bool declaredAttacker { get; private set; } = false;
    public int damage { get; private set; } = 0;
    public Card blockingTarget { get; private set; } = null;
    public CardZone zone { get; private set; }
    public CardPlayer owner { get; private set; }
    public List<Keywords> keywords { get; private set; } = new List<Keywords>();
    public int counters = 0;
    public Action VisualCallback;

    public CardState(CardPlayer owner, CardZone zone)
    {
        this.owner = owner;
        this.zone = zone;
    }
    
    public void Tap()
    {
        tapped = true;
        VisualCallback?.Invoke();
    }

    public void Untap()
    {
        tapped = false;
        VisualCallback?.Invoke();
    }

    public void Endstep()
    {
        damage = 0;
        summoningSick = false;
        VisualCallback?.Invoke();
    }

    public void Heal()
    {
        damage = 0;
        VisualCallback?.Invoke();
    }

    public void AddCounters(int delta)
    {
        counters += delta;
        VisualCallback?.Invoke();
    }

    public void Reset()
    {
        tapped = false;
        declaredAttacker = false;
        damage = 0;
        blockingTarget = null;
        VisualCallback?.Invoke();
    }

    public void ResetForGraveyard()
    {
        tapped = false;
        declaredAttacker = false;
        blockingTarget = null;
        VisualCallback?.Invoke();
    }

    public void DeclareAttacker()
    {
        declaredAttacker = true;
        VisualCallback?.Invoke();
    }

    public void DeclareBlocker(Card card)
    {
        blockingTarget = card;
        VisualCallback?.Invoke();
    }
    
    public void EndCombat()
    {
        blockingTarget = null;
        declaredAttacker = false;
        VisualCallback?.Invoke();
    }

    public void ChangeZone(CardZone newZone)
    {
        zone = newZone;
        VisualCallback?.Invoke();
    }

    public void TakeDamage(int damage)
    {
        this.damage += damage;
        VisualCallback?.Invoke();
    }

    public void SummoningSick(bool sickness)
    {
        summoningSick = sickness;
        VisualCallback?.Invoke();
    }
}

public class Card
{
    private CardData data;
    public CardData NewDataDoNotUse => data;
    public readonly CardState state;
    public List<Trigger> abilities;
    public int Toughness => data.toughness-state.damage+state.counters;
    public int Power => data.power+state.counters;
    public bool HasKeyword(Keywords keyword) => (data.keywords.Contains(keyword)||state.keywords.Contains(keyword));
    public String Name => data.name;
    public List<Keywords> Keywords => data.keywords.Concat(state.keywords).ToList();
    public Sprite Art => data.art;
    public String Description => data.description;
    public Card(CardData data, CardPlayer owner, CardZone zone)
    {
        state = new CardState(owner, zone);
        this.data = data;
    }
    
    public override string ToString()
    {
        if(data?.name!=null) return "<i>"+data.name+"</i>";
        else return base.ToString();
    }

    public void ChangeZone(CardZone newZone)
    {
        if(newZone.zoneType != CardZone.ZoneType.GRAVEYARD) state.Reset();
        state.SummoningSick( !HasKeyword(global::Keywords.QUICK)&&(newZone.zoneType == CardZone.ZoneType.INPLAY));
        state.ChangeZone(newZone);
    }
    
    public void Tap()
    {
        state.Tap();
    }

    public void Untap()
    {
        state.Untap();
    }

    public void Endstep()
    {
        state.Endstep();
    }

    public void Heal()
    {
        state.Heal();
    }

    public void TakeDamage(int damage)
    {
        state.TakeDamage(damage);
    }

    public void DeclareAttacker()
    {
        state.DeclareAttacker();
        if (!HasKeyword(global::Keywords.VIGILANCE))
        {
            Tap();
        }
    }

    public void RegisterTriggers(RoundManager roundManager)
    {
        abilities = new List<Trigger>();
        foreach(TriggerData data in data.abilities)
        {
            abilities.Add(new Trigger(data,roundManager,this));
        }
        foreach(Trigger trigger in abilities) trigger.AddTrigger(roundManager.triggerEventSystem);
    }

    public void UnregisterTriggers(RoundManager roundManager)
    {
        foreach(Trigger trigger in abilities) trigger.RemoveTrigger(roundManager.triggerEventSystem);
    }
    
}

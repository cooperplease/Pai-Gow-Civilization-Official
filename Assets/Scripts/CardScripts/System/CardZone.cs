using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CardZone
{
    public enum ZoneType {HAND, GRAVEYARD, INPLAY, STACK}
    public ZoneType zoneType;
    public readonly CardZoneVisual visual;
    public readonly List<Card> cards = new List<Card>();
    private bool visible;

    public CardZone(ZoneType zoneType, CardZoneVisual visual = null, bool visible = true)
    {
        this.zoneType =  zoneType;
        this.visual = visual;
        this.visible = visible;
    }

    public override String ToString()
    {
        return zoneType.ToString();
    }

    public static void MoveCard(Card card, CardZone to)
    {
        card.state.zone.RemoveCard(card);
        to.AddCard(card);
        card.state.ChangeZone(to);
        card.state.visible = to.visible;
    }

    public bool HasCard(Card card)
    {
        return cards.Contains(card);
    }

    private void AddCard(Card card)
    {
        cards.Add(card);
        card.state.visible = visible;
    }

    public void AddCard(List<Card> card)
    {
        this.cards.AddRange(card);
        foreach (Card newCard in card)
        {
            newCard.state.ChangeZone(this);
            newCard.state.visible = visible;
        }
    }

    private void RemoveCard(Card card)
    {
        cards.Remove(card);
    }
}
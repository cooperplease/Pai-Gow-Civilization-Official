using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManagerUI : MonoBehaviour
{

    [SerializeField] private GameObject ManagerUI;
    [SerializeField] private GameObject CardPrefab;
    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject panel2;
    [SerializeField] private GameObject panel3;
    private CardVisual2D  currentlySelectedCard;
    private List<CardVisual2D> selectedCards = new List<CardVisual2D>();
    [SerializeField] private Button submitButton;
    
    
    
    

    void Start()
    {
        InstantiateCards(GlobalVariables.PlayerData.decks);
        if(submitButton != null) submitButton.interactable =  false;
        submitButton.onClick.AddListener(OnSubmitSwap);
    }

    private void InstantiateCards(CardData[,] _decks)
    //(numPanel, column, row)
    {
        for (int i = 0; i < _decks.GetLength(0); i++)
        {
            for (int j = 0; j < _decks.GetLength(1); j++)
            {
                GameObject newCard;
                if (i == 0)
                {
                    newCard = GameObject.Instantiate(CardPrefab, panel1.transform, false);
                }else if (i == 1)
                {
                    newCard = GameObject.Instantiate(CardPrefab, panel2.transform, false);
                }else newCard = GameObject.Instantiate(CardPrefab, panel3.transform, false);
                CardVisual2D script = newCard.GetComponent<CardVisual2D>();
                script.deckIndex = i;
                script.slotIndex = j;
                script.SetStats(_decks[i, j]);
                script.SetSelectCallback(SelectCard);
                Vector2 cardPosition = GetPosition(i, j);
                newCard.GetComponent<RectTransform>().anchoredPosition = cardPosition;
            }
        }
    }

    private Transform GetPanelTransform(int deckIndex)
    {
        if (deckIndex == 0) return panel1.transform;
        if (deckIndex == 1) return panel2.transform;
        return panel3.transform;
    }
        
    private Vector2 GetPosition(int i, int j)
    {
        float xPos = 0;
        float yPos = 0;
        GameObject panel;
        Vector2 panelPadding = new Vector2(((panel1.GetComponent<RectTransform>().rect.width -
                                           (2 * CardPrefab.GetComponent<RectTransform>().rect.width)) / 3), 
            ((panel1.GetComponent<RectTransform>().rect.height -
              (2 * CardPrefab.GetComponent<RectTransform>().rect.height)) / 3));
            
        

        switch (j)
        {
            case 0:
                xPos += panelPadding.x;
                yPos += panelPadding.y;
                break;
            case 1:
                xPos += panelPadding.x*2 + CardPrefab.GetComponent<RectTransform>().rect.width;
                yPos += panelPadding.y;
                break;
            case 2:
                xPos += panelPadding.x;
                yPos += panelPadding.y*2 + CardPrefab.GetComponent<RectTransform>().rect.height;
                break;
            case 3:
                xPos += panelPadding.x*2 + CardPrefab.GetComponent<RectTransform>().rect.width;
                yPos += panelPadding.y*2 + CardPrefab.GetComponent<RectTransform>().rect.height;
                break;
        }
        return new Vector2(xPos, yPos);
    }

    public void SelectCard(CardVisual2D card)
    {
        if (selectedCards.Contains(card))
        {
            card.SetSelected(false);
            selectedCards.Remove(card);
        }else if (selectedCards.Count < 2)
        {
            card.SetSelected(true);
            selectedCards.Add(card);
        }
        else
        {
            selectedCards[0].SetSelected(false);
            selectedCards.RemoveAt(0);
            
            card.SetSelected(true);
            selectedCards.Add(card);
        }

        if (submitButton != null) submitButton.interactable = (selectedCards.Count == 2);
    }

    public void OnSubmitSwap()
    {
        if (selectedCards.Count != 2) return;
        
        CardVisual2D cardA = selectedCards[0];
        CardVisual2D cardB = selectedCards[1];
        
        swapCards(cardA, cardB);
        ClearSelection();
    }

    private void swapCards(CardVisual2D cardA, CardVisual2D cardB)
    {
        
        CardData[,] decks = GlobalVariables.PlayerData.decks;
        CardData tempData = decks[cardA.deckIndex, cardA.slotIndex];
        decks[cardA.deckIndex, cardA.slotIndex] = decks[cardB.deckIndex, cardB.slotIndex];
        decks[cardB.deckIndex, cardB.slotIndex] = tempData;
        
        int tempDeck = cardA.deckIndex;
        int tempSlot = cardA.slotIndex;
        cardA.deckIndex = cardB.deckIndex;
        cardA.slotIndex = cardB.slotIndex;
        cardB.deckIndex = tempDeck;
        cardB.slotIndex = tempSlot;

        cardA.transform.SetParent(GetPanelTransform(cardA.deckIndex), false);
        cardB.transform.SetParent(GetPanelTransform(cardB.deckIndex), false);
        
        cardA.GetComponent<RectTransform>().anchoredPosition = GetPosition(cardA.deckIndex, cardA.slotIndex);
        cardB.GetComponent<RectTransform>().anchoredPosition = GetPosition(cardB.deckIndex, cardB.slotIndex);
    }

    public void ClearSelection()
    {
        foreach (CardVisual2D card in selectedCards)
        {
            card.SetSelected(false);
        }
        selectedCards.Clear();
        
        if(submitButton != null) submitButton.interactable = false;
    }
    
}

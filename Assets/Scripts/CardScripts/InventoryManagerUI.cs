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
    [SerializeField] private GameObject boosterPanel;

    private CardData[] boosterPack;
    private const int BOOSTER_DECK_INDEX = -1;
    [SerializeField] private float  boosterCardScale = 1.5f;
    
    private CardVisual2D  currentlySelectedCard;
    private List<CardVisual2D> selectedCards = new List<CardVisual2D>();
    [SerializeField] private Button submitButton;
    [SerializeField] private Button doneButton;
    
    void Start()
    {
        InstantiateCards(GlobalVariables.PlayerData.decks);
        if(submitButton != null) submitButton.interactable =  false;
        submitButton.onClick.AddListener(OnSubmitSwap);
        if(doneButton != null) doneButton.onClick.AddListener(OnDoneClicked);
    }

    public void OpenWithBoosterPack(CardData[] boosterCards)
    {
        boosterPack = boosterCards;
        InstantiateBoosterCards(boosterPack);
    }

    private void InstantiateCards(CardData[][] _decks)
    //(numPanel, column, row)
    {
        for (int i = 0; i < _decks.Length; i++)
        {
            for (int j = 0; j < _decks[i].Length; j++)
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
                script.SetStats(_decks[i][j]);
                script.deckIndex = i;
                script.slotIndex = j;
                script.SetSelectCallback(SelectCard);
                Vector2 cardPosition = GetPosition(i, j);
                newCard.GetComponent<RectTransform>().anchoredPosition = cardPosition;
            }
        }
    }

    private void InstantiateBoosterCards(CardData[] _booster)
    {
        if (_booster == null || boosterPanel == null) return;

        boosterPanel.SetActive(true);                
        Canvas.ForceUpdateCanvases();                 
        LayoutRebuilder.ForceRebuildLayoutImmediate(boosterPanel.GetComponent<RectTransform>());

        foreach (Transform child in boosterPanel.transform)
        {
            child.gameObject.SetActive(false);        
            Destroy(child.gameObject);
        }

        for (int j = 0; j < _booster.Length; j++)
        {
            SpawnCardVisual(_booster[j], BOOSTER_DECK_INDEX, j);
        }
    }

    private void SpawnCardVisual(CardData data, int deckIndex, int slotIndex)
    {
        Transform parentPanel = GetPanelTransform(deckIndex);
        GameObject newCard = Instantiate(CardPrefab, parentPanel, false);
        
        CardVisual2D script = newCard.GetComponent<CardVisual2D>();
        script.SetStats(data);
        script.deckIndex = deckIndex;
        script.slotIndex = slotIndex;
        script.SetSelectCallback(SelectCard);
        
        ApplyCardTransform(script, deckIndex, slotIndex);
    }
    
    private int BoosterCardCount => (boosterPack != null && boosterPack.Length > 0) ? boosterPack.Length : 3;

    private float GetBoosterCardScale()
    {
        Rect boosterRect = boosterPanel.GetComponent<RectTransform>().rect;
        
        if (boosterRect.height <= 0 || boosterRect.width <= 0)
            return boosterCardScale;
        
        Rect cardRect = CardPrefab.GetComponent<RectTransform>().rect;
        int count = BoosterCardCount;                                                 

        float heightScale = (boosterRect.height * 0.85f) / cardRect.height;
        float widthScale = (boosterRect.width * 0.85f) / (cardRect.width * count);      

        return Mathf.Min(boosterCardScale, Mathf.Min(heightScale, widthScale));         
    }
    
    private Vector2 GetBoosterPosition(int j, float scale)
    {
        Rect boosterRect = boosterPanel.GetComponent<RectTransform>().rect;
        float cardWidth = CardPrefab.GetComponent<RectTransform>().rect.width * scale;
        int count = BoosterCardCount;

        float gap = cardWidth * 0.15f;
        if (boosterRect.width > 0)
            gap = Mathf.Max(0f, (boosterRect.width - count * cardWidth) / (count + 1));

        float step = cardWidth + gap;
        float x = (j - (count - 1) / 2f) * step;
        return new Vector2(x, 0f);
    }   

    private Transform GetPanelTransform(int deckIndex)
    {
        if(deckIndex == BOOSTER_DECK_INDEX) return boosterPanel.transform;
        if (deckIndex == 0) return panel1.transform;
        if (deckIndex == 1) return panel2.transform;
        return panel3.transform;
    }
        
    private Vector2 GetPosition(int i, int j)
    {
        Rect cardRect = CardPrefab.GetComponent<RectTransform>().rect;
        if (i == BOOSTER_DECK_INDEX)
        {
            Rect boosterRect = boosterPanel.GetComponent<RectTransform>().rect;
            int totalCards = 3;
            
            float xPadding = (boosterRect.width -(totalCards*cardRect.width))/(totalCards+1);
            float yPadding = (boosterRect.height -cardRect.height) / 2f;
            
            float boosterX = xPadding * (j + 1) + (cardRect.width * j);
            return new  Vector2(boosterX, yPadding);
        }
        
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
        
        CardData tempData = GetCardData(cardA.deckIndex, cardA.slotIndex);
        SetCardData(cardA.deckIndex, cardA.slotIndex, GetCardData(cardB.deckIndex, cardB.slotIndex));
        SetCardData(cardB.deckIndex, cardB.slotIndex, tempData);
    
        int tempDeck = cardA.deckIndex;
        int tempSlot = cardA.slotIndex;
        cardA.deckIndex = cardB.deckIndex;
        cardA.slotIndex = cardB.slotIndex;
        cardB.deckIndex = tempDeck;
        cardB.slotIndex = tempSlot;

        cardA.transform.SetParent(GetPanelTransform(cardA.deckIndex), false);
        cardB.transform.SetParent(GetPanelTransform(cardB.deckIndex), false);
    
        ApplyCardTransform(cardA, cardA.deckIndex, cardA.slotIndex);
        ApplyCardTransform(cardB, cardB.deckIndex, cardB.slotIndex);
    }
    
    private CardData GetCardData(int deckIdx, int slotIdx)
    {
        return deckIdx == BOOSTER_DECK_INDEX 
            ? boosterPack[slotIdx] 
            : GlobalVariables.PlayerData.decks[deckIdx][slotIdx];
    }
    
    private void SetCardData(int deckIdx, int slotIdx, CardData data)
    {
        if (deckIdx == BOOSTER_DECK_INDEX) boosterPack[slotIdx] = data;
        else GlobalVariables.PlayerData.decks[deckIdx][slotIdx] = data;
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
    
    private void ApplyCardTransform(CardVisual2D script, int deckIndex, int slotIndex)
    {
        RectTransform cardRect = script.GetComponent<RectTransform>();

        if (deckIndex == BOOSTER_DECK_INDEX)
        {
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);                    
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);         
            cardRect.pivot = new Vector2(0.5f, 0.5f);             

            float scale = GetBoosterCardScale();                             
            script.SetBaseScale(scale);                                     
            cardRect.SetSiblingIndex(slotIndex);
            cardRect.anchoredPosition = GetBoosterPosition(slotIndex, scale);
        }
        else
        {
            RectTransform prefabRect = CardPrefab.GetComponent<RectTransform>();
            cardRect.anchorMin = prefabRect.anchorMin;
            cardRect.anchorMax = prefabRect.anchorMax;
            cardRect.pivot = prefabRect.pivot;

            script.SetBaseScale(1f);
            cardRect.anchoredPosition = GetPosition(deckIndex, slotIndex);
        }
    }
    
    public void OnDoneClicked()
    {
        ClearSelection();

        
        if (boosterPanel != null)
        {
            foreach (Transform child in boosterPanel.transform)
            {
                Destroy(child.gameObject);
            }
            boosterPanel.SetActive(false);
        }
        boosterPack = null;

        
        Time.timeScale = 1f;
        GameplayLock.Unlock();
        
        GameObject rootObj = ManagerUI != null ? ManagerUI : gameObject;
        if (rootObj.scene.IsValid())
        {
            rootObj.SetActive(false);
        }
    }
    
}

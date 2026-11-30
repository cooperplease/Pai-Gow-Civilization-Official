using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class InventoryManagerUI : MonoBehaviour
{

    [SerializeField] private GameObject ManagerUI;
    [SerializeField] private GameObject CardPrefab;
    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject panel2;
    [SerializeField] private GameObject panel3;
    
    
    
    

    void Start()
    {
        
        List<CardData> collection = new List<CardData>();
        for (int i = 0; i < 12; i++)
        {
            collection.Add(CardDataLoader.cardDatabase["Hammond Banks"]);
        }
        CardPlayerData playerData = new CardPlayerData(collection);
        InstantiateCards(playerData.decks);
    }

    private void InstantiateCards(CardData[,] _decks)
    //(numPanel, column, row)
    {
        for (int i = 0; i < _decks.GetLength(0); i++)
        {
            for (int j = 0; j < _decks.GetLength(1); j++)
            {
                GameObject newCard = GameObject.Instantiate(CardPrefab);
                newCard.GetComponent<CardVisual2D>().SetStats(_decks[i, j]);
                Vector2 cardPosition = GetPosition(i, j);
                newCard.transform.position = cardPosition;
            }
        }
    }

    private Vector2 GetPosition(int i, int j)
    {
        float xPos = 0;
        float yPos = 0;
        GameObject panel;
        Vector2 panelPadding = new Vector2(((panel1.GetComponent<RectTransform>().rect.width -
                                           (2 * CardPrefab.GetComponent<CardVisual2D>().canvas.GetComponent<RectTransform>().rect.width)) / 3), 
            ((panel1.GetComponent<RectTransform>().rect.height -
              (2 * CardPrefab.GetComponent<CardVisual2D>().canvas.GetComponent<RectTransform>().rect.height)) / 3));
            
        switch (i)
        {
            case 0:
                xPos += panel1.transform.position.x;
                break;
            case 1:
                xPos += panel2.transform.position.x;
                break;
            case 2:
                xPos += panel3.transform.position.x;
                break;
        }

        yPos += panel1.transform.position.y;

        switch (j)
        {
            case 0:
                xPos += panelPadding.x;
                yPos += panelPadding.y;
                break;
            case 1:
                xPos += panelPadding.x*2 + CardPrefab.GetComponent<CardVisual2D>().canvas.GetComponent<RectTransform>().rect.width;
                yPos += panelPadding.y;
                break;
            case 2:
                xPos += panelPadding.x;
                yPos += panelPadding.y*2 + CardPrefab.GetComponent<CardVisual2D>().canvas.GetComponent<RectTransform>().rect.height;
                break;
            case 3:
                xPos += panelPadding.x*2 + CardPrefab.GetComponent<CardVisual2D>().canvas.GetComponent<RectTransform>().rect.width;
                yPos += panelPadding.y*2 + CardPrefab.GetComponent<CardVisual2D>().canvas.GetComponent<RectTransform>().rect.height;
                break;
        }
        return new Vector2(xPos, yPos);
    }
    
}

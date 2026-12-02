using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Mathematics;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;

public class CardVisual2D : MonoBehaviour
{
    public Card card;

    public Image selection;
    public Canvas canvas;
    public Image art;
    public TextMeshProUGUI cardName;
    public TextMeshProUGUI cardDescription;
    public TextMeshProUGUI stats;
    public TextMeshProUGUI flavorText;
    
    public CardZone currentZone;
    public Collider col; 
    
    private Camera mainCam;
    public float hoverRotationAmount = 2f;
    public float rotationSnapiness = .01f;
    public float movementSnapiness = 1f;
    public Color selectableColor;
    public Color hoveredSelectableColor;
    public Color selectedColor;
    
    public Vector3 basePos;
    public Quaternion baseRot;
    bool hovered = false;
    bool selectable = false;
    bool selected = false;
    
    public Action<CardVisual2D> selectCallback;
  
    private Vector3 moveVelocity = Vector3.zero;

    void Start()
    {
        canvas = this.GetComponentInParent<Canvas>();
    }

    public void SetSelectCallback(Action<CardVisual2D> callback)
    {
        selectCallback = callback;
        Debug.Log("selectCallback");
    }

    public void SetStats(CardData data)
    {
        cardName.text = data.name;
        
        String descriptionText = "";
        foreach (Keywords keyword in data.keywords)
        {
            descriptionText += keyword.ToString();
            descriptionText += " ";
        }
        descriptionText += '\n';
        descriptionText += data.description;
        descriptionText += '\n';
        descriptionText += "<i>"+data.flavorText+"</i>";
        descriptionText += '\n';
        descriptionText += "<size=150%><align=right>"+data.power + "/" + data.toughness + "";
        cardDescription.text = descriptionText;
        if(data.art!=null) art.sprite = data.art;
        
    }

    public void Select()
    {
        selectCallback?.Invoke(this);
    }

    public void SetSelected(bool isSelected)
    {
        selected = isSelected;
        selection.enabled = selected;
        selection.color = selected ? selectedColor : selectableColor;
    }
}
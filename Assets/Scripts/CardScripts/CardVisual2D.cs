using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Mathematics;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.EventSystems;

public class CardVisual2D : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Card card;
    public int deckIndex;
    public int slotIndex;
    public Image selection;
    public Canvas canvas;
    public Image art;
    public TextMeshProUGUI cardName;
    public TextMeshProUGUI cardDescription;
    public TextMeshProUGUI stats;
    public TextMeshProUGUI flavorText;
    public TextMeshProUGUI powerText;
    public TextMeshProUGUI toughnessText;
    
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
    private bool hasCustomBaseScale = false;

    private Vector3 baseScale;
    private Vector3 targetScale;
    
    private Canvas cardCanvas;
    
    [SerializeField] private float zoomSpeed = 12f;
    [SerializeField] private float hoverScale = 1.25f;
    [SerializeField] private int  hoverSortingOrder = 100;
    
    public Action<CardVisual2D> selectCallback;
  
    private Vector3 moveVelocity = Vector3.zero;

    void Start()
    {
        canvas = this.GetComponentInParent<Canvas>();
        if (!hasCustomBaseScale)
        {
            baseScale = Vector3.one;
            transform.localScale = baseScale;
            targetScale = baseScale;
        }

        SetSelected(false);
    }

    public void SetBaseScale(float scale)
    {
        hasCustomBaseScale = true;
        baseScale = new Vector3(scale, scale, 1f);
        transform.localScale = baseScale;
        targetScale = baseScale;
    }

    void Update()
    {
        float step = zoomSpeed * Time.unscaledDeltaTime;
        transform.localScale = Vector3.MoveTowards(transform.localScale, targetScale, step);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hovered) return; 
        hovered = true;
        targetScale = baseScale * hoverScale;

        if (deckIndex != -1)
        {
            transform.SetAsLastSibling();
        }

        if (!selected && selection != null)
        {
            selection.enabled = true;
            selection.color = hoveredSelectableColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject != null &&
            eventData.pointerCurrentRaycast.gameObject.transform.IsChildOf(transform))
        {
            return;
        }

        hovered = false;
        targetScale = baseScale;
        SetSelected(selected);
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
        cardDescription.text = descriptionText;
        if(data.art!=null) art.sprite = data.art;
        this.toughnessText.text = data.toughness.ToString();
        this.powerText.text = data.power.ToString();
        
    }

    public void Select()
    {
        selectCallback?.Invoke(this);
    }

    public void SetSelected(bool isSelected)
    {
        selected = isSelected;
        selection.enabled = selected || hovered;
        selection.color = selected ? selectedColor : hoveredSelectableColor;
    }
}
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Mathematics;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CardVisual : MonoBehaviour
{
    public Card card;

    public Image selection;
    public Canvas canvas;
    public Image art;
    public Image deathIcon;
    public Image summoningSickIcon;
    public TextMeshProUGUI cardName;
    public TextMeshProUGUI cardDescription;
    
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
    
    public Action<CardVisual> selectCallback;
  
    private Vector3 moveVelocity = Vector3.zero;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCam = Camera.main;
    }

    public void SetCard(Card card)
    {
        this.card = card;
        card.state.VisualCallback = SetStats;
        SetStats();
        UpdateZone();
    }

    void SetStats()
    {
        if(card.state == null) Debug.Log("hmm");
        if(card.Name == null) Debug.Log("hmm 2");
        if(cardName.text == null) Debug.Log("hmm 3");
        
        cardName.text = card.Name;
        
        String descriptionText = "";
        foreach (Keywords keyword in card.Keywords)
        {
            descriptionText += keyword.ToString();
            descriptionText += " ";
        }
        descriptionText += '\n';
        descriptionText += card.Description;
        descriptionText += '\n';
        string toughnessColor = "<color=white>";
        string powerColor = "<color=white>";
        if (card.Toughness>card.NewDataDoNotUse.toughness) toughnessColor = "<color=green>";
        if(card.Toughness<card.NewDataDoNotUse.toughness) toughnessColor = "<color=red>";
        if (card.Power>card.NewDataDoNotUse.power) powerColor = "<color=green>";
        if(card.Power<card.NewDataDoNotUse.power) powerColor = "<color=red>";
        
        descriptionText += "<size=150%><align=right>"+powerColor+card.Power + "</color>/" +toughnessColor+ card.Toughness + "</color></size>";
        cardDescription.text = descriptionText;
        if(card.Art!=null) art.sprite = card.Art;
        summoningSickIcon.enabled = card.state.summoningSick;
        
    }
    
    void UpdateZone()
    {
        CardZone newZone = card?.state.zone;
        if (newZone == currentZone) return;

        if (currentZone != null && currentZone.visual != null)
            currentZone.visual.RemoveCard(this);

        currentZone = newZone;
        deathIcon.enabled = (newZone.zoneType == CardZone.ZoneType.GRAVEYARD);

        if (currentZone != null && currentZone.visual != null)
            currentZone.visual.AddCard(this);
    }

    public void SetSelectable(bool selectable)
    {
        this.selectable = selectable;
        selection.enabled = selectable;
    }

    public void SetSelected(bool selected)
    {
        this.selected = selected;
        selection.color = selected ? selectedColor : hoveredSelectableColor;
    }
    
    public static float Damp(float a, float b, float lambda, float dt)
    {
        return Mathf.Lerp(a, b, 1 - Mathf.Exp(-lambda * dt));
    }

    public void UpdateRotation()
    {
        Quaternion goalRot = baseRot;
        quaternion canvasGoalRot = Quaternion.identity;
        
        if (!card.state.visible)
        {
            goalRot*= Quaternion.Euler(0,180,0);
        } else if (hovered)
        {
            canvasGoalRot = Quaternion.Inverse(canvas.transform.parent.rotation) * mainCam.transform.rotation;
            if (Physics.Raycast(mainCam.ScreenPointToRay(Input.mousePosition), out RaycastHit hit))
            {
                Vector3 localPoint = hit.transform.InverseTransformPoint(hit.point);
                
                float x_rot = -localPoint.y;
                float y_rot = -localPoint.x;
                canvasGoalRot *= Quaternion.Euler(-x_rot*hoverRotationAmount, y_rot*hoverRotationAmount, 0);
            }
        }
        else
        {
            if (card != null && card.state != null && card.state.tapped)
            {
                goalRot*= Quaternion.Euler(0,0,90);
            }
        }
        
        transform.rotation = Quaternion.Slerp(transform.rotation, goalRot, rotationSnapiness);
        canvas.transform.localRotation = Quaternion.Slerp(canvas.transform.localRotation, canvasGoalRot, rotationSnapiness);
    }

    public void UpdatePosition()
    {
        Vector3 goalPos = basePos;
        Vector3 newPos = Vector3.SmoothDamp(transform.position,goalPos,ref moveVelocity,movementSnapiness);
        moveVelocity = newPos - transform.position;
        transform.position = newPos;
    }

    public void UpdateCanvasPosition()
    {
        if(hovered)canvas.transform.localScale += (new Vector3(1.5f,1.5f,1)- canvas.transform.localScale) * (5f*Time.deltaTime);
        else canvas.transform.localScale += (new Vector3(1,1,1)- canvas.transform.localScale) * (4f*Time.deltaTime);
        
        if(hovered)canvas.transform.localPosition += (new Vector3(0,0,-1)- canvas.transform.localPosition) * (5f*Time.deltaTime);
        else canvas.transform.localPosition += (new Vector3(0,0,0)- canvas.transform.localPosition) * (4f*Time.deltaTime);
    }

    public void UpdateSelectable()
    {
        if (selectable && !selected)
        {
            if (hovered)
            {
                selection.color = hoveredSelectableColor;
            }
            else
            {
                selection.color = selectableColor;
            }
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        //todo: make this good
        UpdateSelectable();
        UpdatePosition();
        UpdateCanvasPosition();
        UpdateRotation();
        UpdateZone();
    }
    
    void OnMouseOver()
    {
        hovered = true;
        canvas.sortingOrder = 1;
    }

    private void OnMouseDown()
    {
        if (selectable)
        {
            selectCallback?.Invoke(this);
            Debug.Log("selected!");
        }
    }

    void OnMouseExit()
    {
        hovered = false;
        canvas.sortingOrder = 0;
    }
}
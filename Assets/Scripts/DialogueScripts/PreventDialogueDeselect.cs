using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PreventDialogueDeselect : MonoBehaviour
{
    private GameObject lastSelected;

    void Update()
    {
        if (EventSystem.current == null) return;

        GameObject current = EventSystem.current.currentSelectedGameObject;
        
        if (current != null && current.activeInHierarchy)
        {
            lastSelected = current;
        }
        else if (current == null)
        {
            
            if (lastSelected != null && lastSelected.activeInHierarchy)
            {
                Selectable sel = lastSelected.GetComponent<Selectable>();
                if (sel != null && sel.IsInteractable())
                {
                    EventSystem.current.SetSelectedGameObject(lastSelected);
                    return;
                }
            }
            
            Selectable fallback = FindFirstObjectByType<Selectable>();
            if (fallback != null && fallback.IsInteractable())
            {
                EventSystem.current.SetSelectedGameObject(fallback.gameObject);
            }
        }
    }
}
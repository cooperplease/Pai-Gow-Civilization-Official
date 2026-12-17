using UnityEngine;
using System.Collections;
using Yarn.Unity;

public class OpenToFade : MonoBehaviour
{
    [SerializeField] public float duration = 1.5f;
    [SerializeField] public MonoBehaviour[] movementLock;
    
    public PlayerController playerController;

    public DialogueRunner dialogueRunner;
    public string startNode = "WakeUp";

    IEnumerator Start()
    {
        playerController.StopMovement();
        
        CanvasGroup fade = GetComponent<CanvasGroup>();
        fade.alpha = 1;
        
        foreach (var s in movementLock) s.enabled = false;
        
        for (float a = 1; a > 0; a -= Time.deltaTime / duration)
        {
            fade.alpha = a;
            yield return null;
        }
        fade.alpha = 0;

        dialogueRunner?.onDialogueComplete?.AddListener(Unlock);
        dialogueRunner?.StartDialogue(startNode);
    }

    void Unlock()
    {
        dialogueRunner?.onDialogueComplete?.RemoveListener(Unlock);
        foreach(var s in movementLock) s.enabled = true;
    }
}

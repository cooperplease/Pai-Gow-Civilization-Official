using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class ToastManager : MonoBehaviour
{
    public static ToastManager Instance { get; private set; }

    [SerializeField] private DialogueRunner toastRunner;
    private readonly Queue<string> nodeQueue = new Queue<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        toastRunner.onDialogueComplete.AddListener(OnToastNodeComplete);
    }

    public void ShowToast(string nodeName)
    {
        if (toastRunner.IsDialogueRunning)
        {
            nodeQueue.Enqueue(nodeName);
        }
        else
        {
            toastRunner.StartDialogue(nodeName);
        }
    }

    private void OnToastNodeComplete()
    {
        if (nodeQueue.Count > 0)
        {
            string nextNode = nodeQueue.Dequeue();
            toastRunner.StartDialogue(nextNode);
        }
    }
}
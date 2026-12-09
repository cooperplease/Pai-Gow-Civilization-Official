using System.Collections;
using System.Threading;
using UnityEngine;
using Yarn.Unity;
using TMPro;

public class ToastDialoguePresenter : DialoguePresenterBase
{
    [Header("UI References")]
    [SerializeField] private Transform toastContainer;
    [SerializeField] private GameObject toastPrefab;

    [Header("Timing")]
    [SerializeField] private float defaultDuration = 2.5f;
    [SerializeField] private float fadeDuration = 0.25f;

    public override YarnTask OnDialogueStartedAsync()
    {
        return YarnTask.CompletedTask;
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        return YarnTask.CompletedTask;
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        GameObject toastObj = Instantiate(toastPrefab, toastContainer);
        TextMeshProUGUI textLabel = toastObj.GetComponentInChildren<TextMeshProUGUI>();

        if (!string.IsNullOrEmpty(line.CharacterName))
        {
            textLabel.text = $"<b>{line.CharacterName}:</b> {line.TextWithoutCharacterName.Text}";
        }
        else
        {
            textLabel.text = line.TextWithoutCharacterName.Text;
        }

        float holdTime = ParseDurationTag(line.Metadata, defaultDuration);

        StartCoroutine(ToastLifecycle(toastObj, holdTime));

        return YarnTask.CompletedTask;
    }

    public override YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken)
    {
        return YarnTask.FromResult<DialogueOption>(null);
    }

    private float ParseDurationTag(string[] tags, float fallback)
    {
        if (tags == null) return fallback;
        foreach (string tag in tags)
        {
            if (tag.StartsWith("duration:") && float.TryParse(tag.Substring(9), out float customTime))
            {
                return customTime;
            }
        }
        return fallback;
    }

    private IEnumerator ToastLifecycle(GameObject toastObj, float holdTime)
    {
        CanvasGroup canvasGroup = toastObj.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = toastObj.AddComponent<CanvasGroup>();

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        yield return new WaitForSeconds(holdTime);

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        Destroy(toastObj);
    }
}

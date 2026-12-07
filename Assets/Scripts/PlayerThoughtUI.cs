using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerThoughtUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text thoughtText;

    [Header("Head Follow Settings")]
    [Tooltip("Drag CenterEyeAnchor from your Camera Rig here.")]
    [SerializeField] private Transform headTransform;
    [SerializeField] private float distanceFromHead = 1.1f;
    [SerializeField] private float verticalOffset = -0.22f;
    [SerializeField] private float followSmoothSpeed = 6f;

    [Header("Typewriter Settings")]
    [SerializeField] private float charDelay = 0.035f;
    [SerializeField] private float pauseBetweenLines = 1.4f;
    [SerializeField] private float holdAfterLastLine = 3.0f;

    private Coroutine _activeRoutine;

    private void Awake()
    {
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        canvasGroup.alpha = 0f;
        thoughtText.text = string.Empty;
    }

    private void LateUpdate()
    {
        if (headTransform == null || canvasGroup.alpha <= 0.01f) return;

        // Place softly in the lower-center field of view
        Vector3 forwardFlat = Vector3.ProjectOnPlane(headTransform.forward, Vector3.up).normalized;
        if (forwardFlat.sqrMagnitude < 0.001f) forwardFlat = headTransform.forward;

        Vector3 targetPos = headTransform.position + forwardFlat * distanceFromHead + Vector3.up * verticalOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSmoothSpeed);

        Quaternion targetRot = Quaternion.LookRotation(transform.position - headTransform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * followSmoothSpeed);
    }

    // 1 & 2: Triggered ~5s after earthquake finishes when NPC starts calling
    public void PlayHeardHelpPrompt()
    {
        PlayLines(new[]
        {
            "Someone's calling for help...",
            "Where are they?"
        });
    }

    // 3: Triggered when player tries to exit the house before rescuing the NPC
    public void PlayPrematureExitPrompt()
    {
        PlayLines(new[]
        {
            "This isn't right. I should help that person.",
            "Where are they?"
        });
    }

    // 4: Triggered when player enters the NPC's 2m rescue radius
    public void PlayNpcLocatedPrompt()
    {
        PlayLines(new[]
        {
            "\"Follow me, let's get out of here.\"",
            "I should find the exit..."
        });
    }

    // 5: Triggered when the NPC's panic reaches 100% and they faint
    public void PlayNpcFaintedPrompt()
    {
        PlayLines(new[]
        {
            "Oh no, did he just faint?!",
            "I better wake him up soon."
        });
    }

    public void PlayLines(string[] lines)
    {
        if (_activeRoutine != null) StopCoroutine(_activeRoutine);
        _activeRoutine = StartCoroutine(TypeSequenceRoutine(lines));
    }

    private IEnumerator TypeSequenceRoutine(string[] lines)
    {
        // Snap immediately in front of eyes when first appearing
        if (headTransform != null)
        {
            Vector3 forwardFlat = Vector3.ProjectOnPlane(headTransform.forward, Vector3.up).normalized;
            if (forwardFlat.sqrMagnitude < 0.001f) forwardFlat = headTransform.forward;
            transform.position = headTransform.position + forwardFlat * distanceFromHead + Vector3.up * verticalOffset;
            transform.rotation = Quaternion.LookRotation(transform.position - headTransform.position);
        }

        canvasGroup.alpha = 1f;

        for (int i = 0; i < lines.Length; i++)
        {
            thoughtText.text = string.Empty;
            foreach (char c in lines[i])
            {
                thoughtText.text += c;
                yield return new WaitForSeconds(charDelay);
            }

            float waitTime = (i < lines.Length - 1) ? pauseBetweenLines : holdAfterLastLine;
            yield return new WaitForSeconds(waitTime);
        }

        // Fade out cleanly
        while (canvasGroup.alpha > 0f)
        {
            canvasGroup.alpha -= Time.deltaTime * 2f;
            yield return null;
        }
        thoughtText.text = string.Empty;
        _activeRoutine = null;
    }
}
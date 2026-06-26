using System.Collections;
using UnityEngine;

public class ProximityUIPolishController : MonoBehaviour
{
    [Header("References")]
    public Transform viewer;
    public Transform modelTarget;

    [Header("UI Groups")]
    public CanvasGroup movementControls;
    public CanvasGroup overlayUI;

    [Header("Optional Toggle / Detail UI")]
    public CanvasGroup closeToggleUI;

    [Header("Distance Settings")]
    public float overlayActivationDistance = 6.0f;
    public float toggleActivationDistance = 4.0f;

    [Header("Fade Settings")]
    public float uiFadeDuration = 0.6f;

    [Header("Debug")]
    public bool showDebugDistance = false;

    private bool isCloseModeActive = false;
    private Coroutine activeRoutine;

    private void Start()
    {
        SetCanvasGroup(movementControls, 1f, true);
        SetCanvasGroup(overlayUI, 0f, false);
        SetCanvasGroup(closeToggleUI, 0f, false);
    }

    private void Update()
    {
        if (viewer == null || modelTarget == null)
            return;

        float distance = Vector3.Distance(viewer.position, modelTarget.position);

        if (showDebugDistance)
        {
            Debug.Log("Distance to model: " + distance.ToString("F2"));
        }

        bool shouldActivateOverlay = distance <= overlayActivationDistance;

        if (shouldActivateOverlay != isCloseModeActive)
        {
            isCloseModeActive = shouldActivateOverlay;

            if (activeRoutine != null)
                StopCoroutine(activeRoutine);

            activeRoutine = StartCoroutine(HandleCloseMode(isCloseModeActive));
        }

        bool shouldShowToggle = distance <= toggleActivationDistance;
        SetCanvasGroup(closeToggleUI, shouldShowToggle ? 1f : 0f, shouldShowToggle);
    }

    private IEnumerator HandleCloseMode(bool activate)
    {
        if (activate)
        {
            yield return FadeCanvasGroup(overlayUI, overlayUI.alpha, 1f, uiFadeDuration, true);
        }
        else
        {
            yield return FadeCanvasGroup(overlayUI, overlayUI.alpha, 0f, uiFadeDuration, false);
        }
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration, bool interactableWhenDone)
    {
        if (group == null)
            yield break;

        if (to > 0f)
        {
            group.gameObject.SetActive(true);
            group.blocksRaycasts = true;
        }

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            group.alpha = Mathf.Lerp(from, to, smoothT);

            yield return null;
        }

        group.alpha = to;
        group.interactable = interactableWhenDone;
        group.blocksRaycasts = interactableWhenDone;

        if (Mathf.Approximately(to, 0f))
        {
            group.gameObject.SetActive(false);
        }
    }

    private void SetCanvasGroup(CanvasGroup group, float alpha, bool interactable)
    {
        if (group == null)
            return;

        group.alpha = alpha;
        group.interactable = interactable;
        group.blocksRaycasts = interactable;
        group.gameObject.SetActive(alpha > 0f);
    }
}
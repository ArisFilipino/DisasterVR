using UnityEngine;
using UnityEngine.Events;
using Oculus.Interaction;

// Hold the controller trigger on the wound for `holdDuration` seconds to stabilize it.
// Wire InteractableUnityEventWrapper: When Select -> StartTreating, When Unselect -> StopTreating.
public class WoundTreatment : MonoBehaviour
{
    [Header("Treatment")]
    [SerializeField] private float holdDuration = 3f;
    [Tooltip("If true, letting go early resets progress to 0. If false, progress pauses.")]
    [SerializeField] private bool resetOnRelease = true;

    [Header("Feedback")]
    [SerializeField] private Renderer woundRenderer;          // the wound's Mesh Renderer
    [SerializeField] private Color untreatedColor = Color.red;
    [SerializeField] private Color treatedColor = Color.white;
    [SerializeField] private bool useHaptics = true;

    [Header("References")]
    [Tooltip("Disabled when treatment finishes so the wound can't be treated again.")]
    [SerializeField] private RayInteractable rayInteractable;

    [Header("Events")]
    public UnityEvent onTreatmentStarted;
    public UnityEvent onStabilized;

    private float progress;      // seconds held so far
    private bool isTreating;
    private bool isDone;

    // 0..1, handy for UI like an Image.fillAmount progress ring
    public float Progress01 => Mathf.Clamp01(progress / holdDuration);

    private void Awake()
    {
        if (woundRenderer == null) woundRenderer = GetComponent<Renderer>();
        if (rayInteractable == null) rayInteractable = GetComponent<RayInteractable>();
        UpdateVisual();
    }

    [ContextMenu("Start Treating")]
    public void StartTreating()
    {
        if (isDone) return;
        isTreating = true;
        onTreatmentStarted?.Invoke();
        SetHaptics(0.3f);
    }

    [ContextMenu("Stop Treating")]
    public void StopTreating()
    {
        if (isDone) return;
        isTreating = false;
        if (resetOnRelease) progress = 0f;
        UpdateVisual();
        SetHaptics(0f);
    }

    private void Update()
    {
        if (!isTreating || isDone) return;

        progress += Time.deltaTime;
        UpdateVisual();

        if (progress >= holdDuration)
        {
            Complete();
        }
    }

    private void Complete()
    {
        isDone = true;
        isTreating = false;
        progress = holdDuration;
        UpdateVisual();
        SetHaptics(0f);

        if (rayInteractable != null) rayInteractable.enabled = false;

        Debug.Log($"{name}: wound stabilized");
        onStabilized?.Invoke();
    }

    private void UpdateVisual()
    {
        if (woundRenderer == null) return;
        woundRenderer.material.color = Color.Lerp(untreatedColor, treatedColor, Progress01);
    }

    // Vibrates both Touch controllers; amplitude 0 stops it.
    private void SetHaptics(float amplitude)
    {
        if (!useHaptics) return;
        OVRInput.SetControllerVibration(amplitude > 0f ? 0.5f : 0f, amplitude, OVRInput.Controller.Touch);
    }

    private void OnDisable()
    {
        SetHaptics(0f);
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// RoomScene (damaged house). Starts fully blocked by dust (matching DustBuildUp),
/// fires onFullyObscured (debris appears here), then slowly clears to reveal the damage.
/// </summary>
public class DustClear : MonoBehaviour
{
    [Header("Fog (must match DustBuildUp in RoomScene2)")]
    public Color dustColor = new Color(0.55f, 0.50f, 0.43f);
    public float startFogDensity = 3f;
    [Tooltip("Leftover haze after clearing. 0 = fully clear.")]
    public float endFogDensity = 0.02f;

    [Header("Timing")]
    [Tooltip("Seconds to stay fully blocked after the scene loads.")]
    public float holdBeforeClear = 1f;
    public float clearDuration = 5f;
    [Tooltip("Shape of the clearing (x = time 0-1, y = how clear 0-1).")]
    public AnimationCurve clearCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Dust Particles (optional)")]
    public ParticleSystem dustParticles;
    public float startEmissionRate = 60f;

    [Header("Events")]
    [Tooltip("Fires while the view is still fully blocked. Wire DebrisActivator.Activate here.")]
    public UnityEvent onFullyObscured;
    public UnityEvent onCleared;

    private void Awake()
    {
        // Set in Awake so the very first rendered frame is already full of dust.
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = dustColor;
        RenderSettings.fogDensity = startFogDensity;
        SetEmission(startEmissionRate);
    }

    private IEnumerator Start()
    {
        if (dustParticles != null) dustParticles.Play();

        onFullyObscured?.Invoke();

        yield return new WaitForSeconds(holdBeforeClear);

        float elapsed = 0f;
        while (elapsed < clearDuration)
        {
            elapsed += Time.deltaTime;
            float k = clearCurve.Evaluate(Mathf.Clamp01(elapsed / clearDuration));
            RenderSettings.fogDensity = Mathf.Lerp(startFogDensity, endFogDensity, k);
            SetEmission(Mathf.Lerp(startEmissionRate, 0f, k));
            yield return null;
        }

        RenderSettings.fogDensity = endFogDensity;
        if (endFogDensity <= 0f) RenderSettings.fog = false;
        SetEmission(0f);

        onCleared?.Invoke();
    }

    private void SetEmission(float rate)
    {
        if (dustParticles == null) return;
        var emission = dustParticles.emission;
        emission.rateOverTime = rate;
    }
}

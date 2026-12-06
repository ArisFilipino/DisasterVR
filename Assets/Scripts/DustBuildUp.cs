using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// RoomScene2. Wire Begin() to EarthquakeSequence.onQuakeStarted.
/// Thickens fog + dust during the quake until the view is fully blocked,
/// fires onFullyObscured (debris appears here), then clears the dust in the same scene.
/// Optional: load another scene at the peak instead of clearing (off by default).
/// </summary>
public class DustBuildUp : MonoBehaviour
{
    [Header("Build-Up Timing")]
    [Tooltip("Optional. If set, the build-up matches the main quake's length.")]
    public EarthquakeSequence earthquake;
    [Tooltip("Used only if no EarthquakeSequence is assigned.")]
    public float buildUpDuration = 9f;
    [Tooltip("Seconds before the quake ends that the view should be fully blocked.")]
    public float finishBeforeQuakeEnds = 0.5f;
    [Tooltip("Shape of the build-up (x = time 0-1, y = thickness 0-1).")]
    public AnimationCurve buildUpCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(0.6f, 0.3f, 1f, 1f),
        new Keyframe(1f, 1f, 2.5f, 0f));

    [Header("Fog")]
    public Color dustColor = new Color(0.55f, 0.50f, 0.43f);
    [Tooltip("Exponential-squared density at the peak. ~3 hides everything past about half a metre.")]
    public float maxFogDensity = 3f;
    [Tooltip("Leftover haze after clearing. 0 = fog turned off.")]
    public float endFogDensity = 0f;

    [Header("Peak")]
    [Tooltip("Seconds to stay fully blocked (debris swaps in here).")]
    public float holdAtPeak = 1f;
    [Tooltip("Fires while the view is fully blocked. Wire DebrisActivator.Activate here.")]
    public UnityEvent onFullyObscured;

    [Header("Clearing")]
    public float clearDuration = 6f;
    [Tooltip("Shape of the clearing (x = time 0-1, y = how clear 0-1).")]
    public AnimationCurve clearCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    public UnityEvent onCleared;

    [Header("Dust Particles (optional)")]
    public ParticleSystem dustParticles;
    public float maxEmissionRate = 60f;

    [Header("Scene Swap (optional, off by default)")]
    [Tooltip("If on, loads another scene at the peak instead of clearing here.")]
    public bool loadSceneAtPeak = false;
    public string damagedSceneName = "RoomScene";

    private bool _running;

    private void Awake()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = dustColor;
        RenderSettings.fogDensity = 0f;
        SetEmission(0f);
    }

    public void Begin()
    {
        if (_running) return;
        _running = true;
        StartCoroutine(DustRoutine());
    }

    private IEnumerator DustRoutine()
    {
        // 1. Build up during the quake
        float duration = earthquake != null
            ? Mathf.Max(0.5f, earthquake.quakeDuration - finishBeforeQuakeEnds)
            : buildUpDuration;

        if (dustParticles != null) dustParticles.Play();

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float k = buildUpCurve.Evaluate(Mathf.Clamp01(elapsed / duration));
            RenderSettings.fogDensity = maxFogDensity * k;
            SetEmission(maxEmissionRate * k);
            yield return null;
        }
        RenderSettings.fogDensity = maxFogDensity;
        SetEmission(maxEmissionRate);

        // 2. Peak: view fully blocked, swap in the damage
        onFullyObscured?.Invoke();
        yield return new WaitForSeconds(holdAtPeak);

        if (loadSceneAtPeak)
        {
            AsyncOperation load = SceneManager.LoadSceneAsync(damagedSceneName);
            if (load == null)
                Debug.LogError($"[DustBuildUp] Could not load '{damagedSceneName}'. Add it to the Build Profiles scene list.");
            yield break;
        }

        // 3. Clear in the same scene to reveal the damaged house
        elapsed = 0f;
        while (elapsed < clearDuration)
        {
            elapsed += Time.deltaTime;
            float k = clearCurve.Evaluate(Mathf.Clamp01(elapsed / clearDuration));
            RenderSettings.fogDensity = Mathf.Lerp(maxFogDensity, endFogDensity, k);
            SetEmission(Mathf.Lerp(maxEmissionRate, 0f, k));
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

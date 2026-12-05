using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// RoomScene2 (intact house). Wire Begin() to EarthquakeSequence.onQuakeStarted.
/// Thickens fog + dust particles during the quake until the view is fully blocked,
/// then loads the damaged house scene (RoomScene). DustClear takes over there.
/// </summary>
public class DustBuildUp : MonoBehaviour
{
    [Header("Timing")]
    [Tooltip("Optional. If set, the build-up matches the main quake's length.")]
    public EarthquakeSequence earthquake;
    [Tooltip("Used only if no EarthquakeSequence is assigned.")]
    public float buildUpDuration = 9f;
    [Tooltip("Seconds before the quake ends that the view should be fully blocked.")]
    public float finishBeforeQuakeEnds = 1f;
    [Tooltip("Shape of the build-up (x = time 0-1, y = thickness 0-1). Ease-in makes it creep in then swallow the room.")]
    public AnimationCurve buildUpCurve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(0.6f, 0.3f, 1f, 1f),
        new Keyframe(1f, 1f, 2.5f, 0f));

    [Header("Fog (must match DustClear in RoomScene)")]
    public Color dustColor = new Color(0.55f, 0.50f, 0.43f);
    [Tooltip("Exponential-squared density. ~3 hides everything past about half a metre.")]
    public float maxFogDensity = 3f;

    [Header("Dust Particles (optional)")]
    public ParticleSystem dustParticles;
    public float maxEmissionRate = 60f;

    [Header("Scene Swap")]
    public string damagedSceneName = "RoomScene";
    [Tooltip("Seconds to stay fully blocked before loading the damaged scene.")]
    public float holdAtPeak = 0.5f;

    private bool _running;

    private void Awake()
    {
        // Start clear: fog on but at zero density, so nothing changes until the quake.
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
        StartCoroutine(BuildUpRoutine());
    }

    private IEnumerator BuildUpRoutine()
    {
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

        yield return new WaitForSeconds(holdAtPeak);

        // View is fully blocked here, so the load is hidden from the player.
        AsyncOperation load = SceneManager.LoadSceneAsync(damagedSceneName);
        if (load == null)
        {
            Debug.LogError($"[DustBuildUp] Could not load '{damagedSceneName}'. Add it to File > Build Profiles > Scene List.");
            yield break;
        }
        while (!load.isDone) yield return null;
    }

    private void SetEmission(float rate)
    {
        if (dustParticles == null) return;
        var emission = dustParticles.emission;
        emission.rateOverTime = rate;
    }
}

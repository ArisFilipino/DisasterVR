using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EarthquakeSequence : MonoBehaviour
{
    [Header("Targets to Shake")]
    [Tooltip("Parent object containing your room walls, floor, and props.")]
    public Transform environmentRoot;
    [Tooltip("Your root [BuildingBlock] Camera Rig (keep intensity very low for VR comfort).")]
    public Transform cameraRigRoot;

    [Header("Audio Sources")]
    public AudioSource alarmAudio;
    public AudioSource rumbleAudio;

    [Header("Magnitude 7.2 Timing & Intensity")]
    public bool triggerOnStart = true;
    public float warningLeadTime = 2.0f;    // seconds alarm plays before heavy shaking hits
    public float quakeDuration = 10.0f;     // total duration of the earthquake
    public float audioFadeOutDuration = 2.0f; // seconds at the end of the quake to fade audio out
    public float shakeFrequency = 18.0f;    // speed of seismic oscillation

    [Range(0f, 0.3f)]
    public float environmentShakeIntensity = 0.08f; // strong visual room shake (meters)
    [Range(0f, 0.05f)]
    public float cameraRigShakeIntensity = 0.015f;  // subtle physical shake on VR rig

    [Header("Events (For Dust VFX & Debris Later)")]
    public UnityEvent onQuakeStarted;
    public UnityEvent onQuakeFinished;

    private void Start()
    {
        if (triggerOnStart)
        {
            StartEarthquake();
        }
    }

    public void StartEarthquake()
    {
        StopAllCoroutines();
        StartCoroutine(RunEarthquakeRoutine());
    }

    private IEnumerator RunEarthquakeRoutine()
    {
        float origAlarmVol = alarmAudio != null ? alarmAudio.volume : 1f;
        float origRumbleVol = rumbleAudio != null ? rumbleAudio.volume : 1f;

        // start background alarm warning
        if (alarmAudio != null)
        {
            alarmAudio.volume = origAlarmVol;
            alarmAudio.Play();
        }
        yield return new WaitForSeconds(warningLeadTime);

        // start rumble SFX and record exact starting positions
        if (rumbleAudio != null)
        {
            rumbleAudio.volume = 0f;
            rumbleAudio.Play();
        }
        onQuakeStarted?.Invoke();

        Vector3 origEnvPos = environmentRoot != null ? environmentRoot.position : Vector3.zero;
        Vector3 origRigPos = cameraRigRoot != null ? cameraRigRoot.position : Vector3.zero;

        float elapsed = 0f;

        // run earthquake with smooth audio fade-in and fade-out
        while (elapsed < quakeDuration)
        {
            elapsed += Time.deltaTime;

            // smooth 1-second shake ramp up and 1.5-second shake ramp down
            float rampIn = Mathf.Clamp01(elapsed / 1.0f);
            float rampOut = Mathf.Clamp01((quakeDuration - elapsed) / 1.5f);
            float damper = rampIn * rampOut;

            // audio fade-in and fade-out over the final audioFadeOutDuration seconds
            float audioFadeIn = Mathf.Clamp01(elapsed / 0.4f);
            float audioFadeOut = audioFadeOutDuration > 0f
                ? Mathf.Clamp01((quakeDuration - elapsed) / audioFadeOutDuration)
                : 1f;

            if (alarmAudio != null)
                alarmAudio.volume = origAlarmVol * audioFadeOut;

            if (rumbleAudio != null)
                rumbleAudio.volume = origRumbleVol * audioFadeIn * audioFadeOut;

            float seed = Time.time * shakeFrequency;
            Vector3 noise = new Vector3(
                (Mathf.PerlinNoise(seed, 0f) - 0.5f) * 2f,
                (Mathf.PerlinNoise(0f, seed) - 0.5f) * 1.2f,
                (Mathf.PerlinNoise(seed, seed) - 0.5f) * 2f
            );

            if (environmentRoot != null)
                environmentRoot.position = origEnvPos + noise * (environmentShakeIntensity * damper);

            if (cameraRigRoot != null)
                cameraRigRoot.position = origRigPos + noise * (cameraRigShakeIntensity * damper);

            yield return null;
        }

        // snap room and rig back, stop audio, and restore inspector volumes
        if (environmentRoot != null) environmentRoot.position = origEnvPos;
        if (cameraRigRoot != null) cameraRigRoot.position = origRigPos;

        if (rumbleAudio != null)
        {
            rumbleAudio.Stop();
            rumbleAudio.volume = origRumbleVol;
        }
        if (alarmAudio != null)
        {
            alarmAudio.Stop();
            alarmAudio.volume = origAlarmVol;
        }

        onQuakeFinished?.Invoke();
    }
}
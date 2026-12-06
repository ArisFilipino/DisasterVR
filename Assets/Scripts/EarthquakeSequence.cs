using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EarthquakeSequence : MonoBehaviour
{
    [Header("Targets to Shake")]
    [Tooltip("Parent object containing static walls/floors (keep dynamic props outside this).")]
    public Transform environmentRoot;
    [Tooltip("Your root [BuildingBlock] Camera Rig (keep intensity low for VR comfort).")]
    public Transform cameraRigRoot;

    [Header("Physics Furniture to Jolt")]
    [Tooltip("Drag your DynamicFurniture parent object here to auto-include all child Rigidbodies.")]
    public Transform dynamicFurnitureParent;
    public Rigidbody[] dynamicProps;
    public float propJoltForce = 4.5f;
    public float propJoltInterval = 0.25f;

    [Header("Audio Sources")]
    public AudioSource alarmAudio;
    public AudioSource rumbleAudio;

    [Header("Magnitude 7.2 Main Quake")]
    public bool triggerOnStart = true;
    public float warningLeadTime = 2.0f;
    public float quakeDuration = 10.0f;
    public float audioFadeOutDuration = 2.0f;
    public float shakeFrequency = 18.0f;

    [Range(0f, 0.3f)]
    public float environmentShakeIntensity = 0.08f;
    [Range(0f, 0.05f)]
    public float cameraRigShakeIntensity = 0.015f;

    [Header("Aftershocks")]
    public bool enableAftershocks = true;
    public int aftershockCount = 2;
    public float minDelayBetweenAftershocks = 12.0f;
    public float maxDelayBetweenAftershocks = 22.0f;
    public float minAftershockDuration = 2.5f;
    public float maxAftershockDuration = 4.5f;
    [Range(0.1f, 0.8f)]
    public float aftershockIntensityScale = 0.45f; // 45% of main quake strength

    [Header("Events")]
    public UnityEvent onQuakeStarted;
    public UnityEvent onQuakeFinished;
    public UnityEvent onAftershockStarted;

    private Vector3 _origEnvPos;
    private Vector3 _origRigPos;
    private float _origAlarmVol;
    private float _origRumbleVol;

    private void Start()
    {
        if (dynamicFurnitureParent != null)
        {
            dynamicProps = dynamicFurnitureParent.GetComponentsInChildren<Rigidbody>();
        }

        if (triggerOnStart)
        {
            StartEarthquake();
        }
    }

    public void StartEarthquake()
    {
        StopAllCoroutines();
        StartCoroutine(FullSeismicSequence());
    }

    private IEnumerator FullSeismicSequence()
    {
        _origEnvPos = environmentRoot != null ? environmentRoot.position : Vector3.zero;
        _origRigPos = cameraRigRoot != null ? cameraRigRoot.position : Vector3.zero;
        _origAlarmVol = alarmAudio != null ? alarmAudio.volume : 1f;
        _origRumbleVol = rumbleAudio != null ? rumbleAudio.volume : 1f;

        // 1. Warning Alarm
        if (alarmAudio != null)
        {
            alarmAudio.volume = _origAlarmVol;
            alarmAudio.Play();
        }
        yield return new WaitForSeconds(warningLeadTime);

        // 2. Main Quake
        onQuakeStarted?.Invoke();
        yield return StartCoroutine(ShakeRoutine(quakeDuration, 1.0f, true));
        onQuakeFinished?.Invoke();

        // 3. Aftershocks
        if (enableAftershocks)
        {
            for (int i = 0; i < aftershockCount; i++)
            {
                float waitTime = Random.Range(minDelayBetweenAftershocks, maxDelayBetweenAftershocks);
                yield return new WaitForSeconds(waitTime);

                float shockDuration = Random.Range(minAftershockDuration, maxAftershockDuration);
                onAftershockStarted?.Invoke();
                yield return StartCoroutine(ShakeRoutine(shockDuration, aftershockIntensityScale, false));
            }
        }
    }

    private IEnumerator ShakeRoutine(float duration, float intensityMultiplier, bool playAlarm)
    {
        if (rumbleAudio != null)
        {
            rumbleAudio.volume = 0f;
            rumbleAudio.Play();
        }

        float elapsed = 0f;
        float nextJoltTime = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float rampIn = Mathf.Clamp01(elapsed / 0.6f);
            float rampOut = Mathf.Clamp01((duration - elapsed) / 1.0f);
            float damper = rampIn * rampOut;

            float audioFadeIn = Mathf.Clamp01(elapsed / 0.3f);
            float audioFadeOut = audioFadeOutDuration > 0f
                ? Mathf.Clamp01((duration - elapsed) / audioFadeOutDuration)
                : 1f;

            if (playAlarm && alarmAudio != null)
                alarmAudio.volume = _origAlarmVol * audioFadeOut;

            if (rumbleAudio != null)
                rumbleAudio.volume = (_origRumbleVol * intensityMultiplier) * audioFadeIn * audioFadeOut;

            float seed = Time.time * shakeFrequency;
            Vector3 noise = new Vector3(
                (Mathf.PerlinNoise(seed, 0f) - 0.5f) * 2f,
                (Mathf.PerlinNoise(0f, seed) - 0.5f) * 1.2f,
                (Mathf.PerlinNoise(seed, seed) - 0.5f) * 2f
            );

            if (environmentRoot != null)
                environmentRoot.position = _origEnvPos + noise * (environmentShakeIntensity * intensityMultiplier * damper);

            if (cameraRigRoot != null)
                cameraRigRoot.position = _origRigPos + noise * (cameraRigShakeIntensity * intensityMultiplier * damper);

            // Apply physical impulses to loose furniture
            if (elapsed >= nextJoltTime)
            {
                nextJoltTime = elapsed + propJoltInterval;
                JoltDynamicProps(intensityMultiplier);
            }

            yield return null;
        }

        if (environmentRoot != null) environmentRoot.position = _origEnvPos;
        if (cameraRigRoot != null) cameraRigRoot.position = _origRigPos;

        if (rumbleAudio != null)
        {
            rumbleAudio.Stop();
            rumbleAudio.volume = _origRumbleVol;
        }
        if (playAlarm && alarmAudio != null)
        {
            alarmAudio.Stop();
            alarmAudio.volume = _origAlarmVol;
        }
    }

    private void JoltDynamicProps(float intensityMultiplier)
    {
        if (dynamicProps == null) return;

        foreach (Rigidbody rb in dynamicProps)
        {
            if (rb == null) continue;

            rb.isKinematic = false;
            Vector3 impulse = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(0.05f, 0.3f), // slight upward hop to break floor friction
                Random.Range(-1f, 1f)
            ).normalized * (propJoltForce * intensityMultiplier);

            rb.AddForce(impulse, ForceMode.Impulse);
        }
    }
}

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class RoomScene2GrabDropAudio : MonoBehaviour
{
    public enum ObjectWeight { Light, Heavy }

    [Header("Sound Effects")]
    public AudioClip grabSound;
    public AudioClip lightDropSound;
    public AudioClip heavyDropSound;

    [Header("Object Settings")]
    public ObjectWeight weight = ObjectWeight.Light;
    public float minimumImpactSpeed = 0.3f;

    private XRGrabInteractable grabInteractable;
    private AudioSource audioSource;
    private bool waitingForLanding;
    private float releaseTime;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        // Detects when the object is picked up
        grabInteractable.firstSelectEntered.AddListener(OnGrab);

        // Detects when the object is released
        grabInteractable.lastSelectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.firstSelectEntered.RemoveListener(OnGrab);
        grabInteractable.lastSelectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        waitingForLanding = false;

        if (grabSound != null)
            audioSource.PlayOneShot(grabSound);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        // Waits for the released object to hit a surface
        waitingForLanding = true;
        releaseTime = Time.time;
    }

    private void Update()
    {
        // Cancels if the object does not land within the five seconds
        if (waitingForLanding && Time.time - releaseTime > 5f)
            waitingForLanding = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!waitingForLanding ||
            collision.relativeVelocity.magnitude < minimumImpactSpeed)
            return;

        waitingForLanding = false;

        AudioClip impactClip = weight == ObjectWeight.Heavy
            ? heavyDropSound
            : lightDropSound;

        if (impactClip != null)
            audioSource.PlayOneShot(impactClip);
    }

    // Audio-only testing without a headse
    [ContextMenu("Test Grab Audio")]
    private void TestGrabAudio()
    {
        if (grabSound != null)
            GetComponent<AudioSource>().PlayOneShot(grabSound);
    }

    [ContextMenu("Test Drop Audio")]
    private void TestDropAudio()
    {
        AudioClip impactClip = weight == ObjectWeight.Heavy
            ? heavyDropSound
            : lightDropSound;

        if (impactClip != null)
            GetComponent<AudioSource>().PlayOneShot(impactClip);
    }
}

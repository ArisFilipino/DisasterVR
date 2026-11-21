using UnityEngine;
using Oculus.Interaction;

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

    private Grabbable grabbable;
    private AudioSource audioSource;
    private bool isGrabbed = false;
    private float lastDropTime = -1f;

    private void Awake()
    {
        grabbable = GetComponent<Grabbable>();
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // 3D spatial audio at the object's position
    }

    private void OnEnable()
    {
        if (grabbable != null)
        {
            grabbable.WhenPointerEventRaised += HandlePointerEventRaised;
        }
    }

    private void OnDisable()
    {
        if (grabbable != null)
        {
            grabbable.WhenPointerEventRaised -= HandlePointerEventRaised;
        }
    }

    private void HandlePointerEventRaised(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            if (!isGrabbed)
            {
                isGrabbed = true;
                if (grabSound != null)
                {
                    audioSource.PlayOneShot(grabSound);
                }
            }
        }
        else if (evt.Type == PointerEventType.Unselect || evt.Type == PointerEventType.Cancel)
        {
            isGrabbed = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isGrabbed) return;
        if (collision.relativeVelocity.magnitude < minimumImpactSpeed) return;
        if (Time.time - lastDropTime < 0.15f) return;

        AudioClip clipToPlay = weight == ObjectWeight.Heavy ? heavyDropSound : lightDropSound;
        if (clipToPlay == null)
        {
            clipToPlay = lightDropSound != null ? lightDropSound : heavyDropSound;
        }

        if (clipToPlay != null)
        {
            lastDropTime = Time.time;
            audioSource.PlayOneShot(clipToPlay);
        }
    }
}
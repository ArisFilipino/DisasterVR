
using UnityEngine;

// Thid plays a continuous footstep loop while the player is walking
[RequireComponent(typeof(AudioSource))]
public class RoomScene2LoopingFootsteps : MonoBehaviour
{
    [Header("Player Reference")]
    public Transform playerTransform;

    [Header("Audio")]
    public AudioClip footstepsLoop;

    [Header("Walking Detection")]
    public float minimumWalkingSpeed = 0.15f;
    public float teleportThreshold = 1f;

    private AudioSource footstepsSource;
    private Vector3 previousPosition;

    private void Awake()
    {
        footstepsSource = GetComponent<AudioSource>();

        // Keeps repeating the audio until the player stopss
        footstepsSource.loop = true;
        footstepsSource.playOnAwake = false;
    }

    private void Start()
    {
        if (playerTransform == null)
            playerTransform = transform;

        footstepsSource.clip = footstepsLoop;

        previousPosition = playerTransform.position;
    }

    private void Update()
    {
        if (playerTransform == null || footstepsSource.clip == null)
        {
            StopFootsteps();
            return;
        }

        Vector3 position = playerTransform.position;
        Vector3 movement = position - previousPosition;

        // Only counts horizontal movement
        movement.y = 0f;

        previousPosition = position;

        float distance = movement.magnitude;

        // Ignore teleportation.
        bool teleported = distance > teleportThreshold;

        float speed = distance /
            Mathf.Max(Time.deltaTime, 0.0001f);

        bool walking = !teleported &&
            speed >= minimumWalkingSpeed;

        if (walking)
        {
            // Start once and keep looping while moving.
            if (!footstepsSource.isPlaying)
                footstepsSource.Play();
        }
        else
        {
            StopFootsteps();
        }
    }

    private void StopFootsteps()
    {
        if (footstepsSource != null &&
            footstepsSource.isPlaying)
        {
            footstepsSource.Stop();
        }
    }

    private void OnDisable()
    {
        StopFootsteps();
    }
}

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class NPCHelpCaller : MonoBehaviour
{
    [Header("Timing Settings")]
    [Tooltip("Delay in seconds after the earthquake finishes before shouting starts.")]
    public float initialDelay = 5.0f;

    [Tooltip("Minimum and maximum pause (in seconds) between each shout.")]
    public float minShoutInterval = 2.5f;
    public float maxShoutInterval = 5.5f;

    [Header("Detection Settings")]
    [Tooltip("Drag your player's CenterEyeAnchor or VR Camera Rig here.")]
    public Transform playerHead;
    [Tooltip("Distance in meters at which the player counts as having found the NPC.")]
    public float rescueDistance = 2.0f;

    private AudioSource _audioSource;
    private Coroutine _helpRoutine;
    private bool _isFound = false;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!_isFound && _helpRoutine != null && playerHead != null)
        {
            float dist = Vector3.Distance(transform.position, playerHead.position);
            if (dist <= rescueDistance)
            {
                MarkNPCFound();
            }
        }
    }

    // hook to EarthquakeSequence -> On Quake Finished ()
    public void StartCallingForHelp()
    {
        if (_isFound) return;

        if (_helpRoutine != null) StopCoroutine(_helpRoutine);
        _helpRoutine = StartCoroutine(ShoutLoopRoutine());
    }

    private IEnumerator ShoutLoopRoutine()
    {
        // wait 5 seconds after the earthquake ends
        yield return new WaitForSeconds(initialDelay);

        while (!_isFound)
        {
            if (_audioSource != null && _audioSource.clip != null)
            {
                _audioSource.Play();
                // wait for the clip to finish playing plus a randomized pause
                float waitTime = _audioSource.clip.length + Random.Range(minShoutInterval, maxShoutInterval);
                yield return new WaitForSeconds(waitTime);
            }
            else
            {
                yield return new WaitForSeconds(Random.Range(minShoutInterval, maxShoutInterval));
            }
        }
    }

    // triggered automatically if the player's collider enters the SphereCollider trigger
    private void OnTriggerEnter(Collider other)
    {
        if (_isFound) return;

        if (playerHead != null && other.transform.IsChildOf(playerHead.root))
        {
            MarkNPCFound();
        }
    }

    public void MarkNPCFound()
    {
        if (_isFound) return;
        _isFound = true;

        if (_helpRoutine != null)
        {
            StopCoroutine(_helpRoutine);
            _helpRoutine = null;
        }

        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }

        Debug.Log("NPC located by player!");
    }
}
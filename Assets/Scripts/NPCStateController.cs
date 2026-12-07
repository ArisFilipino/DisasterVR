using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro; // Remove this line and change TMP_Text to Text if using Legacy UI Text

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(NavMeshAgent))]
public class NPCStateController : MonoBehaviour
{
    public enum NPCState { Idle, CallingForHelp, Following, Fainted }

    [Header("Current State (Read-Only)")]
    public NPCState currentState = NPCState.Idle;

    [Header("1. Help Shout Settings")]
    public float initialShoutDelay = 5.0f;
    public float minShoutInterval = 2.5f;
    public float maxShoutInterval = 5.5f;
    public float rescueDistance = 2.5f;

    [Header("2. Player & VR Hand References")]
    [Tooltip("Drag CenterEyeAnchor here.")]
    public Transform playerHead;
    [Tooltip("Drag LeftHandAnchor here.")]
    public Transform leftHand;
    [Tooltip("Drag RightHandAnchor here.")]
    public Transform rightHand;

    [Header("3. Panic Meter Settings")]
    [Range(0f, 100f)] public float panicMeter = 20f;
    public float calmDistance = 2.2f;       // Closer than this lowers panic
    public float farDistance = 3.8f;        // Further than this spikes panic
    public float calmRate = 4.0f;           // Panic lost per sec when player is close
    public float baselinePanicRate = 2.5f;  // Panic gained per sec at medium distance
    public float farPanicRate = 8.5f;       // Panic gained per sec when left behind

    [Header("4. Faint & VR CPR Settings")]
    [Range(0f, 100f)] public float wakeUpMeter = 0f;
    public float cprHandReach = 1.4f;       // Max distance from hands to fainted NPC (covers chest when lying down)
    public float pumpDownSpeed = -0.30f;    // Downward hand speed (m/s) to count a compression
    public float gainPerPump = 14.0f;       // Wake-up progress per CPR compression
    public float decayGraceTime = 1.6f;     // Seconds allowed between pumps before decay starts
    public float wakeUpDecayRate = 22.0f;   // Wake-up lost per sec if player stops CPR
    public float faintedFloorOffset = 0.18f;// Vertical lift when lying down so the character's back sits on the floor

    [Header("5. Character Visual Reference")]
    [Tooltip("Drag the child 3D character model (e.g., 'hero') here so only the visual model lies down while NavMeshAgent stays upright.")]
    public Transform characterVisual;

    [Header("6. Upper-Right HUD References")]
    public GameObject hudCanvas;
    public Slider statusSlider;
    public Image sliderFillImage;
    public TMP_Text statusLabel;            // Change to 'Text' if using Legacy UI Text
    public Color panicBarColor = new Color(1f, 0.3f, 0.18f);
    public Color wakeUpBarColor = new Color(0.2f, 0.85f, 0.45f);

    [Header("7. Player Thought UI")]
    [Tooltip("Drag PlayerThoughtCanvas (with PlayerThoughtUI) here.")]
    public PlayerThoughtUI thoughtUI;

    private AudioSource _audioSource;
    private NavMeshAgent _agent;
    private Coroutine _shoutRoutine;
    private Quaternion _uprightRotation;
    private Quaternion _faintedRotation;
    private Vector3 _visualUprightPos;
    private Quaternion _visualUprightRot;

    // CPR tracking
    private float _prevLeftY;
    private float _prevRightY;
    private bool _handsWereDown;
    private float _lastPumpTime;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _agent = GetComponent<NavMeshAgent>();
        _uprightRotation = transform.rotation;
        _faintedRotation = _uprightRotation * Quaternion.Euler(-90f, 0f, 0f);

        if (characterVisual != null)
        {
            _visualUprightPos = characterVisual.localPosition;
            _visualUprightRot = characterVisual.localRotation;
        }

        _agent.isStopped = true;
        if (hudCanvas != null) hudCanvas.SetActive(false);
    }

    // Hook this to EarthquakeSequence -> On Quake Finished ()
    public void StartCallingForHelp()
    {
        if (currentState != NPCState.Idle) return;

        currentState = NPCState.CallingForHelp;
        if (_shoutRoutine != null) StopCoroutine(_shoutRoutine);
        _shoutRoutine = StartCoroutine(ShoutLoopRoutine());
    }

    private IEnumerator ShoutLoopRoutine()
    {
        yield return new WaitForSeconds(initialShoutDelay);

        // Prompts 1 & 2: "Someone's calling for help..." -> "Where are they?"
        if (thoughtUI != null)
        {
            thoughtUI.PlayHeardHelpPrompt();
        }

        while (currentState == NPCState.CallingForHelp)
        {
            if (_audioSource != null && _audioSource.clip != null)
            {
                _audioSource.Play();
                yield return new WaitForSeconds(_audioSource.clip.length + Random.Range(minShoutInterval, maxShoutInterval));
            }
            else
            {
                yield return new WaitForSeconds(Random.Range(minShoutInterval, maxShoutInterval));
            }
        }
    }

    private void Update()
    {
        if (playerHead == null) return;

        switch (currentState)
        {
            case NPCState.CallingForHelp:
                UpdateCallingForHelp();
                break;

            case NPCState.Following:
                UpdateFollowing();
                break;

            case NPCState.Fainted:
                UpdateFaintedCPR();
                break;
        }
    }

    private void UpdateCallingForHelp()
    {
        float dist = Vector3.Distance(transform.position, playerHead.position);
        if (dist <= rescueDistance)
        {
            EnterFollowingState();
        }
    }

    private void EnterFollowingState()
    {
        // Only trigger the "located" thought the first time the NPC is rescued (not after CPR revival)
        bool wasCallingForHelp = (currentState == NPCState.CallingForHelp);

        currentState = NPCState.Following;

        if (_shoutRoutine != null)
        {
            StopCoroutine(_shoutRoutine);
            _shoutRoutine = null;
        }
        if (_audioSource != null && _audioSource.isPlaying)
        {
            _audioSource.Stop();
        }

        // Stand character back upright
        if (characterVisual != null)
        {
            characterVisual.localPosition = _visualUprightPos;
            characterVisual.localRotation = _visualUprightRot;
        }
        else
        {
            transform.rotation = _uprightRotation;
        }

        if (_agent.isOnNavMesh)
        {
            _agent.updateRotation = true;
            _agent.isStopped = false;
        }

        if (wasCallingForHelp && thoughtUI != null)
        {
            // Prompt 4: "\"Follow me, let's get out of here.\"" -> "I should find the exit..."
            thoughtUI.PlayNpcLocatedPrompt();
        }

        // if (hudCanvas != null) hudCanvas.SetActive(true);
        UpdateHUD("NPC PANIC", panicMeter, panicBarColor);
    }

    private void UpdateFollowing()
    {
        // 1. NavMesh follow player
        if (_agent.isOnNavMesh)
        {
            _agent.SetDestination(playerHead.position);
        }

        // 2. Calculate distance-based Panic change
        float dist = Vector3.Distance(transform.position, playerHead.position);
        if (dist <= calmDistance)
        {
            panicMeter -= calmRate * Time.deltaTime;
        }
        else if (dist >= farDistance)
        {
            panicMeter += farPanicRate * Time.deltaTime;
        }
        else
        {
            panicMeter += baselinePanicRate * Time.deltaTime;
        }

        panicMeter = Mathf.Clamp(panicMeter, 0f, 100f);
        UpdateHUD("NPC PANIC", panicMeter, panicBarColor);

        // 3. Check if Panic maxed out
        if (panicMeter >= 100f)
        {
            EnterFaintedState();
        }
    }

    private void EnterFaintedState()
    {
        currentState = NPCState.Fainted;
        wakeUpMeter = 0f;
        _handsWereDown = false;
        _lastPumpTime = Time.time;

        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = true;
            _agent.updateRotation = false; // Prevent NavMeshAgent from forcing the NPC upright
            _agent.ResetPath();
        }

        // Lay character flat on their back on the floor for CPR
        if (characterVisual != null)
        {
            characterVisual.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            characterVisual.localPosition = _visualUprightPos + new Vector3(0f, faintedFloorOffset, 0f);
        }
        else
        {
            transform.rotation = _faintedRotation;
        }

        if (leftHand != null) _prevLeftY = leftHand.position.y;
        if (rightHand != null) _prevRightY = rightHand.position.y;

        UpdateHUD("PERFORM CPR!", wakeUpMeter, wakeUpBarColor);

        if (thoughtUI != null)
        {
            thoughtUI.PlayNpcFaintedPrompt();
        }
    }

    private void UpdateFaintedCPR()
    {
        bool withinReach = false;

        if (leftHand != null && rightHand != null)
        {
            float leftDist = Vector3.Distance(leftHand.position, transform.position);
            float rightDist = Vector3.Distance(rightHand.position, transform.position);
            withinReach = (leftDist <= cprHandReach && rightDist <= cprHandReach);

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            float leftVelY = (leftHand.position.y - _prevLeftY) / dt;
            float rightVelY = (rightHand.position.y - _prevRightY) / dt;

            _prevLeftY = leftHand.position.y;
            _prevRightY = rightHand.position.y;

            if (withinReach)
            {
                // 1. Physical VR gesture: downward compression stroke with both controllers
                if (!_handsWereDown && leftVelY <= pumpDownSpeed && rightVelY <= pumpDownSpeed)
                {
                    _handsWereDown = true;
                    RegisterCprPump("VR Hand Compression");
                }
                else if (_handsWereDown && leftVelY > 0.1f && rightVelY > 0.1f)
                {
                    _handsWereDown = false;
                }
            }
        }

        // Also check playerHead proximity (covers full body length when lying down)
        if (!withinReach && playerHead != null)
        {
            withinReach = Vector3.Distance(playerHead.position, transform.position) <= (cprHandReach + 0.6f);
        }

        // 2. Simulator / Quest Trigger fallback (works with Unity 6 New Input System + Meta XR Simulator 'T' key)
        bool cKeyPressed = Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame;
        bool triggerPressed = OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger) ||
                            OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger);

        if (withinReach && (cKeyPressed || triggerPressed))
        {
            RegisterCprPump(cKeyPressed ? "Keyboard C" : "Index Trigger");
        }

        // Drain Wake Up meter if player stops pumping for more than decayGraceTime seconds
        if (Time.time - _lastPumpTime > decayGraceTime)
        {
            wakeUpMeter = Mathf.Clamp(wakeUpMeter - wakeUpDecayRate * Time.deltaTime, 0f, 100f);
        }

        UpdateHUD("PERFORM CPR!", wakeUpMeter, wakeUpBarColor);

        // Revive NPC when Wake Up meter reaches 100%
        if (wakeUpMeter >= 100f)
        {
            panicMeter = 30f; // Recovered with manageable panic
            EnterFollowingState();
        }
    }

    private void RegisterCprPump(string source)
    {
        _lastPumpTime = Time.time;
        wakeUpMeter = Mathf.Clamp(wakeUpMeter + gainPerPump, 0f, 100f);
        Debug.Log($"[CPR] Pump registered via {source}! WakeUpMeter = {wakeUpMeter:F0}/100");
    }

    private void UpdateHUD(string label, float value, Color barColor)
    {
        if (statusLabel != null) statusLabel.text = label;
        if (statusSlider != null) statusSlider.value = value;
        if (sliderFillImage != null) sliderFillImage.color = barColor;
    }
}
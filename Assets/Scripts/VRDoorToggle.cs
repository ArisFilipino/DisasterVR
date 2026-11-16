using System.Collections;
using UnityEngine;

public class VRDoorToggle : MonoBehaviour
{
    [Header("Hinge Settings")]
    public float openAngle = 90f; // change to -90f to swing the opposite direction
    public float swingSpeed = 4f;

    [Header("Hand Touch Settings")]
    [Tooltip("How close (in meters) the hand/controller must be to touch the door.")]
    public float touchDistance = 0.15f;
    [Tooltip("If checked, user must touch the door AND press Trigger or Grip.")]
    public bool requireButtonPress = true;

    [Header("Highlight Objects (Auto-Found by Name if Empty)")]
    public GameObject hoverHighlight;
    public GameObject selectHighlight;

    [Header("Optional Hand References (Auto-Found if Empty)")]
    public Transform leftHandAnchor;
    public Transform rightHandAnchor;

    private Collider doorCollider;
    private bool isOpen = false;
    private float lastToggleTime = -1f;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Coroutine swingRoutine;

    private void Awake()
    {
        doorCollider = GetComponent<Collider>();
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);

        // automatically find your child highlight objects if not assigned in the inspector
        if (hoverHighlight == null)
        {
            Transform hoverChild = transform.Find("HoverHighlight");
            if (hoverChild != null) hoverHighlight = hoverChild.gameObject;
        }
        if (selectHighlight == null)
        {
            Transform selectChild = transform.Find("SelectHighlight");
            if (selectChild != null) selectHighlight = selectChild.gameObject;
        }

        SetHighlightState(false, false);
    }

    private void Start()
    {
        if (leftHandAnchor == null || rightHandAnchor == null)
        {
            OVRCameraRig rig = FindFirstObjectByType<OVRCameraRig>();
            if (rig != null)
            {
                if (leftHandAnchor == null) leftHandAnchor = rig.leftHandAnchor;
                if (rightHandAnchor == null) rightHandAnchor = rig.rightHandAnchor;
            }
        }
    }

    private void Update()
    {
        if (doorCollider == null) return;

        bool anyHandHovering = false;
        bool anyHandSelecting = false;

        EvaluateHand(leftHandAnchor, OVRInput.Controller.LTouch, ref anyHandHovering, ref anyHandSelecting);
        EvaluateHand(rightHandAnchor, OVRInput.Controller.RTouch, ref anyHandHovering, ref anyHandSelecting);

        if (anyHandSelecting)
        {
            SetHighlightState(false, true);
        }
        else if (anyHandHovering)
        {
            SetHighlightState(true, false);
        }
        else
        {
            SetHighlightState(false, false);
        }
    }

    private void EvaluateHand(Transform hand, OVRInput.Controller controller, ref bool isHovering, ref bool isSelecting)
    {
        if (hand == null) return;

        Vector3 closestPoint = doorCollider.ClosestPoint(hand.position);
        float distance = Vector3.Distance(hand.position, closestPoint);

        if (distance <= touchDistance)
        {
            isHovering = true;

            bool holdingButton =
                OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger, controller) ||
                OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, controller);

            bool pressedButtonDown =
                OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger, controller) ||
                OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger, controller);

            if (holdingButton)
            {
                isSelecting = true;
            }

            if (requireButtonPress)
            {
                if (pressedButtonDown)
                {
                    ToggleDoor();
                }
            }
            else if (Time.time - lastToggleTime > 0.75f)
            {
                isSelecting = true;
                ToggleDoor();
            }
        }
    }

    private void SetHighlightState(bool hoverActive, bool selectActive)
    {
        if (hoverHighlight != null && hoverHighlight.activeSelf != hoverActive)
            hoverHighlight.SetActive(hoverActive);

        if (selectHighlight != null && selectHighlight.activeSelf != selectActive)
            selectHighlight.SetActive(selectActive);
    }

    [ContextMenu("Test Toggle Door")]
    public void ToggleDoor()
    {
        lastToggleTime = Time.time;
        isOpen = !isOpen;

        if (swingRoutine != null)
            StopCoroutine(swingRoutine);

        swingRoutine = StartCoroutine(SwingDoor(isOpen ? openRotation : closedRotation));
    }

    private IEnumerator SwingDoor(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                targetRotation,
                Time.deltaTime * swingSpeed
            );
            yield return null;
        }
        transform.localRotation = targetRotation;
    }
}
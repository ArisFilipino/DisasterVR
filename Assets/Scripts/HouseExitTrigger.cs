using UnityEngine;
using UnityEngine.Events;

public class HouseExitTrigger : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the NPC GameObject here.")]
    public NPCStateController npc;

    [Tooltip("Drag your root [BuildingBlock] Camera Rig here.")]
    public Transform cameraRigRoot;

    [Tooltip("Drag CenterEyeAnchor here (used to detect player entering the trigger).")]
    public Transform playerHead;

    [Tooltip("Empty GameObject placed inside the house where the player teleports back to.")]
    public Transform insideHouseReturnPoint;

    [Tooltip("Drag PlayerThoughtCanvas (with PlayerThoughtUI) here.")]
    public PlayerThoughtUI thoughtUI;

    [Header("Successful Exit Settings")]
    [Tooltip("How close (in meters) the following NPC must be to the player to count as escaping together.")]
    public float maxNpcExitDistance = 4.0f;
    public UnityEvent onEscapedWithNPC;

    private float _lastTeleportTime = -2f;
    private bool _hasEscaped = false;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasEscaped || npc == null || cameraRigRoot == null || playerHead == null) return;
        if (Time.time - _lastTeleportTime < 1.5f) return;

        if (!other.transform.IsChildOf(cameraRigRoot) && other.transform != cameraRigRoot) return;

        // 1. Player hasn't rescued the NPC yet -> teleport back inside
        if (npc.currentState == NPCStateController.NPCState.Idle ||
            npc.currentState == NPCStateController.NPCState.CallingForHelp)
        {
            _lastTeleportTime = Time.time;
            TeleportPlayerInside();
            thoughtUI?.PlayPrematureExitPrompt();
            return;
        }

        // 2. NPC is Following and close enough behind the player -> allow escape
        if (npc.currentState == NPCStateController.NPCState.Following)
        {
            float npcDist = Vector3.Distance(npc.transform.position, playerHead.position);
            if (npcDist <= maxNpcExitDistance)
            {
                _hasEscaped = true;
                Debug.Log("[HouseExitTrigger] Player exited safely with the NPC!");
                onEscapedWithNPC?.Invoke();
            }
            else
            {
                // Optional: remind player to wait if NPC fell too far behind
                thoughtUI?.PlayLines(new[] { "They're too far behind. I should wait for them." });
            }
        }
    }

    private void TeleportPlayerInside()
    {
        if (insideHouseReturnPoint == null) return;

        Vector3 headOffset = cameraRigRoot.position - playerHead.position;
        headOffset.y = 0f;

        CharacterController cc = cameraRigRoot.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        cameraRigRoot.position = insideHouseReturnPoint.position + headOffset;

        if (cc != null) cc.enabled = true;
    }
}
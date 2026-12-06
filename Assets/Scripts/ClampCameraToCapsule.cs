using UnityEngine;
using Oculus.Interaction.Locomotion;

public class ClampCameraToCapsule : MonoBehaviour
{
    [SerializeField] private FirstPersonLocomotor locomotor;
    [SerializeField] private Transform centerEyeAnchor;
    [SerializeField] private float maxAllowedOffset = 0.08f;

    private void LateUpdate()
    {
        if (locomotor == null || centerEyeAnchor == null) return;

        Vector3 capsulePos = transform.position;
        Vector3 eyePos = centerEyeAnchor.position;

        // Measure horizontal drift between the head and the physics capsule
        float horizontalDrift = Vector2.Distance(
            new Vector2(capsulePos.x, capsulePos.z),
            new Vector2(eyePos.x, eyePos.z)
        );

        if (horizontalDrift > maxAllowedOffset)
        {
            locomotor.ResetPlayerToCharacter();
        }
    }
}
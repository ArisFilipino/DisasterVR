using UnityEngine;

/// <summary>
/// Put this on the "Dynamic Props" parent. On load, every MeshCollider under it that
/// belongs to a non-kinematic Rigidbody is switched to Convex, because Unity physics
/// can't simulate concave mesh colliders on dynamic Rigidbodies (the earthquake jolts these props).
/// </summary>
[DefaultExecutionOrder(-1000)]
public class ConvexDynamicColliders : MonoBehaviour
{
    [Tooltip("Log each collider that gets changed.")]
    public bool logChanges = false;

    private void Awake()
    {
        int changed = 0;
        foreach (MeshCollider mc in GetComponentsInChildren<MeshCollider>(true))
        {
            if (mc.convex) continue;
            Rigidbody rb = mc.attachedRigidbody != null ? mc.attachedRigidbody : mc.GetComponentInParent<Rigidbody>();
            if (rb == null) continue;

            mc.convex = true;
            changed++;
            if (logChanges) Debug.Log($"[ConvexDynamicColliders] Made convex: {mc.name}", mc);
        }
        if (logChanges) Debug.Log($"[ConvexDynamicColliders] {changed} mesh colliders set to convex.");
    }
}

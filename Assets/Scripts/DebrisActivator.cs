using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// RoomScene (damaged house). Hides Enzo's debris on load and shows it when
/// Activate() is called (wired to DustClear.onFullyObscured), so it appears behind the dust.
/// </summary>
public class DebrisActivator : MonoBehaviour
{
    [Tooltip("The 'Debris' parent object in RoomScene.")]
    public GameObject debrisRoot;
    [Tooltip("Hide the debris as soon as the scene loads.")]
    public bool hideOnAwake = true;
    [Tooltip("Optional sound when the debris appears (e.g. rubble settling).")]
    public AudioSource activateSound;

    public UnityEvent onDebrisActivated;

    private void Awake()
    {
        if (hideOnAwake && debrisRoot != null) debrisRoot.SetActive(false);
    }

    public void Activate()
    {
        if (debrisRoot == null)
        {
            Debug.LogWarning("[DebrisActivator] No debrisRoot assigned.");
            return;
        }
        debrisRoot.SetActive(true);
        if (activateSound != null) activateSound.Play();
        onDebrisActivated?.Invoke();
    }
}

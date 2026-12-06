
using UnityEngine;
using UnityEngine.UIElements;

public class NPCStatusHUD : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;

    private ProgressBar panicBar;
    private Label panicValue;

    private float maxPanic = 100f;

    private void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

        panicBar = root.Q<ProgressBar>("PanicBar");
        panicValue = root.Q<Label>("PanicValue");

        panicBar.lowValue = 0;
        panicBar.highValue = maxPanic;

        UpdatePanic(0);
    }

    public void UpdatePanic(float panic)
    {
        panic = Mathf.Clamp(panic, 0, maxPanic);

        panicBar.value = panic;

        float percentage = panic / maxPanic * 100f;

        panicValue.text = Mathf.RoundToInt(percentage) + "%";

        VisualElement fill = panicBar.Q<VisualElement>(
            "unity-progress-bar__progress"
        );

        if (fill != null)
        {
            if (percentage < 40)
                fill.style.backgroundColor = Color.green;
            else if (percentage < 75)
                fill.style.backgroundColor = Color.yellow;
            else
                fill.style.backgroundColor = Color.red;
        }
    }
}

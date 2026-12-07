using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NPCStatusHUDv2 : MonoBehaviour
{
    [Header("HUD References")]
    [SerializeField] private Slider panicSlider;
    [SerializeField] private TMP_Text panicText;
    [SerializeField] private Image fillImage;

    [Header("Panic Settings")]
    [SerializeField] private float maxPanic = 100f;

    private float currentPanic = 0f;

    private void Start()
    {
        panicSlider.minValue = 0;
        panicSlider.maxValue = maxPanic;
        panicSlider.interactable = false;

        UpdateHUD();
    }

    public void SetPanic(float value)
    {
        currentPanic = Mathf.Clamp(value, 0, maxPanic);
        UpdateHUD();
    }

    public void IncreasePanic(float amount)
    {
        SetPanic(currentPanic + amount);
    }

    public void DecreasePanic(float amount)
    {
        SetPanic(currentPanic - amount);
    }

    private void UpdateHUD()
    {
        panicSlider.value = currentPanic;

        panicText.text =
            $"PANIC: {currentPanic:0} / {maxPanic:0}";

        if (currentPanic >= 70)
        {
            fillImage.color = Color.red;
        }
        else if (currentPanic >= 40)
        {
            fillImage.color = new Color(1f, 0.6f, 0f);
        }
        else
        {
            fillImage.color = Color.green;
        }
    }
}

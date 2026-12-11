using UnityEngine;
using UnityEngine.Events;

public class FloatDataZeroTrigger : MonoBehaviour
{
    [Header("Data Source")]
    public FloatData floatData;

    [Header("Event to Trigger at 0")]
    public UnityEvent onReachZero;

    private bool hasTriggered = false;

    private void OnEnable()
    {
        if (floatData != null)
        {
            // Listen to your FloatData's built-in event
            floatData.onValueChanged.AddListener(CheckValue);
            
            // Also check immediately when the scene starts in case it's already 0
            CheckValue();
        }
    }

    private void OnDisable()
    {
        if (floatData != null)
        {
            // Clean up the listener when disabled/destroyed
            floatData.onValueChanged.RemoveListener(CheckValue);
        }
    }

    private void CheckValue()
    {
        // Uses capital 'V' to match public float Value in your FloatData script
        if (floatData.Value <= 0f && !hasTriggered)
        {
            hasTriggered = true;
            onReachZero.Invoke();
        }
        // Automatically resets if the value goes back above 0 (e.g., on restart)
        else if (floatData.Value > 0f)
        {
            hasTriggered = false;
        }
    }
}

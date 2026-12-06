using UnityEngine;
using UnityEngine.UI;

// Shows a CombatHealth value on a UI Slider (HUD health bar).
// Player bar: assign Target Health in the Inspector.
// Enemy bar: the enemy is spawned at run-time, so CombatGameManager calls SetTarget().
public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public CombatHealth targetHealth;

    private void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        if (slider == null)
        {
            Debug.LogError("HealthBar: Slider is not assigned.");
            enabled = false;
            return;
        }

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.interactable = false; // The player shouldn't be able to drag the bar.
        slider.value = 1f;
    }

    public void SetTarget(CombatHealth health)
    {
        targetHealth = health;
        UpdateBar();
    }

    private void Update()
    {
        UpdateBar();
    }

    private void UpdateBar()
    {
        // The enemy may be destroyed after it dies (bonus) - keep the bar as it is.
        if (slider == null || targetHealth == null)
            return;

        slider.value = (float)targetHealth.GetCurrentHealth() / targetHealth.maxHealth;
    }
}

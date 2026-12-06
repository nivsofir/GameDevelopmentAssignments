using UnityEngine;

// Attach to Player (the same GameObject as its Animator).
// Animation Events inside the PlayerPunch clip call EnablePunchHitbox and DisablePunchHitbox,
// so the punch collider is active only during the hit frames of the animation.
public class CombatPunchEvents : MonoBehaviour
{
    public CombatPunchHitbox punchHitbox;

    private static string PunchState = "PlayerPunch";

    private Collider2D hitboxCollider;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (punchHitbox != null)
            hitboxCollider = punchHitbox.GetComponent<Collider2D>();

        if (animator == null || hitboxCollider == null)
        {
            Debug.LogError("CombatPunchEvents: Assign Punch Hitbox (with a Collider2D) and check the Player Animator.");
            enabled = false;
            return;
        }

        SetHitboxActive(false);
    }

    // Animation Event
    public void EnablePunchHitbox()
    {
        if (hitboxCollider == null)
            return;

        punchHitbox.ResetForPunch();
        SetHitboxActive(true);
    }

    // Animation Event
    public void DisablePunchHitbox()
    {
        SetHitboxActive(false);
    }

    private void Update()
    {
        // Safety: keep the hitbox off if the punch ended before the Disable event.
        if (hitboxCollider.enabled && !animator.GetCurrentAnimatorStateInfo(0).IsName(PunchState))
            SetHitboxActive(false);
    }

    private void OnDisable()
    {
        SetHitboxActive(false);
    }

    private void SetHitboxActive(bool active)
    {
        if (hitboxCollider != null)
            hitboxCollider.enabled = active;
    }
}

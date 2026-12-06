using UnityEngine;
using UnityEngine.InputSystem;

public class CombatPlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float depthSpeedMultiplier = 0.7f; // up/down (depth) is a bit slower, like in beat 'em up games
    public CombatGameManager gameManager;

    // Walkable area - keeps the player on the floor and inside the screen.
    public bool limitWalkArea = true;
    public float minX = -6f;
    public float maxX = 6f;
    public float minY = -3f;
    public float maxY = 0.5f;

    private static string IsWalkingParam = "IsWalking";
    private static string PunchTrigger = "Punch";
    private static string PunchState = "PlayerPunch";
    private static string DieState = "PlayerDie";

    private Rigidbody2D rb;
    private Animator animator;
    private CombatHealth health;
    private Vector2 movement = Vector2.zero;
    private float originalScaleX;
    private bool deathAnimationPlayed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<CombatHealth>();
        originalScaleX = Mathf.Abs(transform.localScale.x);

        if (rb == null || animator == null || health == null)
        {
            Debug.LogError("CombatPlayerMovement: Player is missing Rigidbody2D, Animator, or CombatHealth.");
            enabled = false;
            return;
        }

        if (gameManager == null)
            Debug.LogWarning("CombatPlayerMovement: Game Manager is not assigned.");

        if (speed < 0f)
        {
            Debug.LogWarning("CombatPlayerMovement: Speed can't be negative. Using 0 instead.");
            speed = 0f;
        }

        depthSpeedMultiplier = Mathf.Max(0f, depthSpeedMultiplier);

        if (limitWalkArea && (minX >= maxX || minY >= maxY))
        {
            Debug.LogWarning("CombatPlayerMovement: Walk area Min values must be smaller than Max values. Walk area limit is off.");
            limitWalkArea = false;
        }
    }

    private void Update()
    {
        if (health.IsDead())
        {
            StopMoving();
            PlayDeathAnimation();
            return;
        }

        if (!CanControl())
        {
            StopMoving();
            return;
        }

        ReadMovement();
        animator.SetBool(IsWalkingParam, movement.sqrMagnitude > 0f);
        CombatUtilities.FaceDirection(transform, movement.x, originalScaleX, 0f);

        TryPunch();
    }

    private void FixedUpdate()
    {
        Vector2 nextPosition = rb.position + movement * speed * Time.fixedDeltaTime;

        if (limitWalkArea)
            nextPosition = ClampToWalkArea(nextPosition);

        rb.MovePosition(nextPosition);
    }

    private Vector2 ClampToWalkArea(Vector2 position)
    {
        position.x = Mathf.Clamp(position.x, minX, maxX);
        position.y = Mathf.Clamp(position.y, minY, maxY);
        return position;
    }

    private bool CanControl()
    {
        if (Keyboard.current == null || health.IsDead())
            return false;

        if (gameManager != null && gameManager.IsGameOver())
            return false;

        return true;
    }

    private void ReadMovement()
    {
        float d = Keyboard.current.dKey.value;
        float a = Keyboard.current.aKey.value;
        float w = Keyboard.current.wKey.value;
        float s = Keyboard.current.sKey.value;

        movement = new Vector2(d - a, w - s).normalized;
        movement.y *= depthSpeedMultiplier;
    }

    // Optional (the assignment says it's not required): play the death animation once.
    private void PlayDeathAnimation()
    {
        if (deathAnimationPlayed)
            return;

        deathAnimationPlayed = true;

        animator.Play(DieState, 0, 0f);
    }

    private void StopMoving()
    {
        movement = Vector2.zero;
        animator.SetBool(IsWalkingParam, false);
    }

    private void TryPunch()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        // Don't start a new punch until the current punch animation is finished.
        if (UtilityFunctions.IsAnimationFinished(animator, PunchState))
            animator.SetTrigger(PunchTrigger);
    }
}
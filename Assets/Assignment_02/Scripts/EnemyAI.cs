using System.Collections;
using UnityEngine;

// Enemy behaviour: chase the player, attack while in range, get hurt, die.
// The game uses 4-direction movement with depth (like Streets of Rage):
// the Y axis is the depth, so the enemy first lines up with the player's row (same Y)
// and stands to the side of the player before attacking.
// Values that differ between enemy types (like attackDamage) are overridden in the Prefab Variants.
public class EnemyAI : MonoBehaviour
{
    // Shown above the enemy health bar (override it in each Prefab Variant)
    public string displayName = "Enemy";

    // Chasing
    public float speed = 2.5f;
    public float stoppingDistance = 0.1f;   // how close to the chase point counts as "arrived"
    public float standOffsetX = 0.6f;       // how far to the side of the player the enemy stands
    public float faceDeadZone = 0.05f;

    // Attacking
    public int attackDamage = 30;
    public float hitDistance = 1.0f;        // max horizontal distance for the punch to hit
    public float depthTolerance = 0.25f;    // max vertical (depth) distance to attack / hit
    public float attackCooldown = 2f;

    // Bonus - blink and disappear after death
    public bool blinkAfterDeath = true;
    public float blinkDuration = 1f;
    public int blinkCount = 4;

    // Animator states and parameters
    private static string IdleState = "EnemyIdle";
    private static string PunchState = "EnemyPunch";
    private static string HurtState = "EnemyHurt";
    private static string DieState = "EnemyDie";
    private static string IsChasingParam = "IsChasing";

    private Rigidbody2D rb;
    private Animator animator;
    private CombatHealth health;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private CombatHealth playerHealth;
    private float originalScaleX;

    private bool playerInRange;
    private bool isAttacking;
    private bool isHurt;
    private bool isDead;
    private bool hasHitThisAttack;
    private float nextAttackTime;

    private Coroutine attackCoroutine;
    private Coroutine hurtCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<CombatHealth>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScaleX = Mathf.Abs(transform.localScale.x);

        ValidateValues();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(CombatUtilities.PlayerTag);
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = playerObject.GetComponent<CombatHealth>();
        }

        if (rb == null || animator == null || health == null || player == null || playerHealth == null)
        {
            Debug.LogError("EnemyAI: Missing Rigidbody2D / Animator / CombatHealth, or no object tagged Player with CombatHealth.");
            enabled = false;
        }
    }

    private void ValidateValues()
    {
        speed = Mathf.Max(0f, speed);
        stoppingDistance = Mathf.Max(0f, stoppingDistance);
        standOffsetX = Mathf.Max(0f, standOffsetX);
        hitDistance = Mathf.Max(0f, hitDistance);
        depthTolerance = Mathf.Max(0f, depthTolerance);

        if (stoppingDistance >= depthTolerance)
            Debug.LogWarning("EnemyAI: Stopping Distance should be smaller than Depth Tolerance, or the enemy may stop before lining up with the player.");
        attackCooldown = Mathf.Max(0f, attackCooldown);

        if (attackDamage <= 0)
        {
            Debug.LogWarning("EnemyAI: Attack Damage must be above 0. Using 1 instead.");
            attackDamage = 1;
        }

        if (blinkCount < 1)
            blinkCount = 1;

        if (blinkDuration <= 0f)
            blinkDuration = 1f;
    }

    private void Update()
    {
        if (isDead)
            return;

        if (health.IsDead())
        {
            Die();
            return;
        }

        if (playerHealth.IsDead())
        {
            // Let the last punch finish before going idle.
            if (isAttacking)
                return;

            StopAttack();
            SetChasing(false);
            PlayAnimation(IdleState);
            enabled = false; // The game is over, nothing left to do.
            return;
        }

        if (isHurt || isAttacking)
            return;

        float directionX = player.position.x - transform.position.x;
        CombatUtilities.FaceDirection(transform, directionX, originalScaleX, faceDeadZone);

        bool inAttackPosition = IsInAttackPosition();

        // The player moved to another row while the enemy was waiting between attacks.
        if (!inAttackPosition && attackCoroutine != null)
            StopAttack();

        SetChasing(!inAttackPosition && GetDistanceToChasePoint() > stoppingDistance);

        if (inAttackPosition && attackCoroutine == null)
            attackCoroutine = StartCoroutine(AttackLoop());
    }

    private void FixedUpdate()
    {
        if (isDead || isHurt || isAttacking || IsInAttackPosition())
            return;

        Vector2 toChasePoint = GetChasePoint() - rb.position;
        float distance = toChasePoint.magnitude;

        if (distance > stoppingDistance)
        {
            float step = Mathf.Min(speed * Time.fixedDeltaTime, distance);
            rb.MovePosition(rb.position + toChasePoint.normalized * step);
        }
    }

    // ---------- Position ----------

    // The point the enemy walks to: always the player's row (Y).
    // On X: if the enemy is far, it walks to standOffsetX from the player (on its own side).
    // If it is already that close, it keeps its X and only lines up on Y - it never backs away.
    private Vector2 GetChasePoint()
    {
        float distanceX = transform.position.x - player.position.x;
        float targetX = transform.position.x;

        if (Mathf.Abs(distanceX) > standOffsetX)
        {
            float side = distanceX >= 0f ? 1f : -1f;
            targetX = player.position.x + side * standOffsetX;
        }

        return new Vector2(targetX, player.position.y);
    }

    private float GetDistanceToChasePoint()
    {
        return Vector2.Distance(transform.position, GetChasePoint());
    }

    private float GetDepthDistance()
    {
        return Mathf.Abs(player.position.y - transform.position.y);
    }

    // In range (trigger) AND on the same row as the player.
    private bool IsInAttackPosition()
    {
        return playerInRange && GetDepthDistance() <= depthTolerance;
    }

    // ---------- Range (called by EnemyAttackRange) ----------

    public void SetPlayerInRange(bool inRange)
    {
        if (isDead || !enabled)
            return;

        playerInRange = inRange;

        if (!inRange && attackCoroutine != null)
        {
            // Player left the range: stop attacking and go back to chasing.
            if (isAttacking)
                nextAttackTime = Time.time + attackCooldown;

            StopAttack();

            if (!isHurt)
                PlayAnimation(IdleState);
        }
    }

    // ---------- Attack ----------

    private IEnumerator AttackLoop()
    {
        // Wait for whatever is left of the cooldown (from the last attack or from getting hurt).
        float waitTime = nextAttackTime - Time.time;
        if (waitTime > 0f)
            yield return new WaitForSeconds(waitTime);

        while (IsInAttackPosition() && !playerHealth.IsDead())
        {
            isAttacking = true;
            hasHitThisAttack = false;
            SetChasing(false);
            PlayAnimation(PunchState);

            // Wait one frame so the Animator switches state, then wait until the punch finishes.
            yield return null;
            while (!UtilityFunctions.IsAnimationFinished(animator, PunchState))
                yield return null;

            isAttacking = false;
            PlayAnimation(IdleState);

            // Wait between attacks.
            nextAttackTime = Time.time + attackCooldown;
            yield return new WaitForSeconds(attackCooldown);
        }

        attackCoroutine = null;
    }

    // Animation Event on EnemyPunch, at the impact frame.
    public void DealAttackDamage()
    {
        if (!enabled || !isAttacking || isHurt || isDead || hasHitThisAttack ||
            playerHealth == null || playerHealth.IsDead())
            return;

        // The punch is horizontal: the player must be close on X and on the same row (Y).
        float distanceX = Mathf.Abs(player.position.x - transform.position.x);
        if (!playerInRange || distanceX > hitDistance || GetDepthDistance() > depthTolerance)
            return;

        hasHitThisAttack = true;
        playerHealth.TakeDamage(attackDamage);
    }

    private void StopAttack()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        isAttacking = false;
    }

    // ---------- Hurt (called by CombatPunchHitbox) ----------

    public void OnDamaged()
    {
        if (isDead || !enabled)
            return;

        if (health.IsDead())
        {
            Die();
            return;
        }

        // Getting hurt cancels the attack and resets its timer.
        StopAttack();
        StopHurt();
        hurtCoroutine = StartCoroutine(PlayHurt());
    }

    private IEnumerator PlayHurt()
    {
        isHurt = true;
        SetChasing(false);
        PlayAnimation(HurtState);

        yield return null;
        while (!UtilityFunctions.IsAnimationFinished(animator, HurtState))
            yield return null;

        isHurt = false;
        hurtCoroutine = null;

        // Full cooldown again, counted from the end of the hurt animation.
        nextAttackTime = Time.time + attackCooldown;
        PlayAnimation(IdleState);
    }

    private void StopHurt()
    {
        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
            hurtCoroutine = null;
        }

        isHurt = false;
    }

    // ---------- Death ----------

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        StopAttack();
        StopHurt();
        SetChasing(false);
        PlayAnimation(DieState);

        // Required: the dead enemy stays on the ground.
        // Bonus: blink for blinkDuration seconds and disappear.
        if (blinkAfterDeath)
            StartCoroutine(BlinkAndDisappear());
    }

    private IEnumerator BlinkAndDisappear()
    {
        yield return null;
        while (!UtilityFunctions.IsAnimationFinished(animator, DieState))
            yield return null;

        if (spriteRenderer != null)
        {
            int toggles = blinkCount * 2;
            float interval = blinkDuration / toggles;

            for (int i = 0; i < toggles; i++)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled;
                yield return new WaitForSeconds(interval);
            }
        }
        else
        {
            yield return new WaitForSeconds(blinkDuration);
        }

        Destroy(gameObject);
    }

    // ---------- Helpers ----------

    private void PlayAnimation(string stateName)
    {
        animator.Play(stateName, 0, 0f);
    }

    private void SetChasing(bool chasing)
    {
        animator.SetBool(IsChasingParam, chasing);
    }
}
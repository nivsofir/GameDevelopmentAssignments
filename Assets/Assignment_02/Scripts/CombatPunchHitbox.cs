using UnityEngine;

// Attach to Player/PunchHitbox (a child with a trigger Collider2D).
// The collider is turned on and off by the PlayerPunch animation (see CombatPunchEvents).
public class CombatPunchHitbox : MonoBehaviour
{
    public int damage = 50;
    public float depthTolerance = 0.25f; // max vertical (depth) distance between player and enemy to hit

    private bool alreadyHit;

    private void Awake()
    {
        if (damage <= 0)
        {
            Debug.LogWarning("CombatPunchHitbox: Damage must be above 0. Using 1 instead.");
            damage = 1;
        }

        depthTolerance = Mathf.Max(0f, depthTolerance);
    }

    // Called at the start of every punch, so each punch can hit only once.
    public void ResetForPunch()
    {
        alreadyHit = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (alreadyHit || !other.CompareTag(CombatUtilities.EnemyTag))
            return;

        // The punch is horizontal, so only enemies on the same row (Y) get hit.
        Transform owner = transform.parent != null ? transform.parent : transform;
        if (Mathf.Abs(other.transform.position.y - owner.position.y) > depthTolerance)
            return;

        CombatHealth enemyHealth = other.GetComponent<CombatHealth>();
        if (enemyHealth == null || enemyHealth.IsDead())
            return;

        alreadyHit = true;
        enemyHealth.TakeDamage(damage);

        EnemyAI enemyAI = other.GetComponent<EnemyAI>();
        if (enemyAI != null)
            enemyAI.OnDamaged();
    }
}

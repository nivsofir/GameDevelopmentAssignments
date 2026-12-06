using UnityEngine;

// Attach to EnemyBase/AttackRange (a child with a trigger CircleCollider2D).
// Tells the EnemyAI when the player enters or leaves the attack range.
public class EnemyAttackRange : MonoBehaviour
{
    public EnemyAI enemyAI;

    private void Awake()
    {
        if (enemyAI == null)
        {
            Debug.LogError("EnemyAttackRange: Enemy AI is not assigned.");
            enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemyAI != null && other.CompareTag(CombatUtilities.PlayerTag))
            enemyAI.SetPlayerInRange(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemyAI != null && other.CompareTag(CombatUtilities.PlayerTag))
            enemyAI.SetPlayerInRange(false);
    }
}

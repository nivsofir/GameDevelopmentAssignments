using TMPro;
using UnityEngine;

// Checks for win / lose and shows the result message in the center of the screen.
public class CombatGameManager : MonoBehaviour
{
    public CombatHealth playerHealth;
    public TMP_Text resultText;
    public HealthBar enemyHealthBar; // Optional - the enemy's HUD health bar
    public TMP_Text enemyLabel;      // Optional - the title above the enemy health bar
    public string winMessage = "You Won";
    public string loseMessage = "You Lose";

    private CombatHealth enemyHealth;
    private bool gameOver;

    private void Awake()
    {
        if (playerHealth == null)
            Debug.LogError("CombatGameManager: Player Health is not assigned.");

        if (resultText == null)
        {
            Debug.LogError("CombatGameManager: Result Text is not assigned.");
            return;
        }

        resultText.text = "";
        resultText.gameObject.SetActive(false);
    }

    // Called by EnemySpawner after the enemy is created.
    public void SetEnemy(CombatHealth health)
    {
        enemyHealth = health;

        if (enemyHealthBar != null)
            enemyHealthBar.SetTarget(health);

        UpdateEnemyLabel(health);
    }

    // Shows the enemy type (e.g. "Strong Enemy") in the same color as the enemy.
    private void UpdateEnemyLabel(CombatHealth health)
    {
        if (enemyLabel == null || health == null)
            return;

        EnemyAI enemyAI = health.GetComponent<EnemyAI>();
        if (enemyAI != null)
            enemyLabel.text = enemyAI.displayName;

        SpriteRenderer enemySprite = health.GetComponent<SpriteRenderer>();
        if (enemySprite != null)
            enemyLabel.color = enemySprite.color;
    }

    private void Update()
    {
        if (gameOver || playerHealth == null || enemyHealth == null)
            return;

        if (playerHealth.IsDead())
            EndGame(loseMessage);
        else if (enemyHealth.IsDead())
            EndGame(winMessage);
    }

    private void EndGame(string message)
    {
        gameOver = true;
        Debug.Log(message);

        if (resultText != null)
        {
            resultText.text = message;
            resultText.gameObject.SetActive(true);
        }
    }

    public bool IsGameOver()
    {
        return gameOver;
    }
}
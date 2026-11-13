
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int scoreValue = 10;

    public GameManager gameManager;
    public CoinSpawner coinSpawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !gameManager.IsGameOver())
        {
            gameManager.AddScore(scoreValue);

            Destroy(gameObject);

            coinSpawner.CoinCollected();
        }
    }
}

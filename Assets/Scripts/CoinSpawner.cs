
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject[] coinPrefabs;

    public int coinsPerBatch = 5;

    public float minX = -4f;
    public float maxX = 4f;
    public float minY = -3f;
    public float maxY = 3f;

    public GameManager gameManager;

    private int remainingCoins = 0;

    void Start()
    {
        SpawnBatch();
    }

    void SpawnBatch()
    {
        remainingCoins = coinsPerBatch;

        for (int i = 0; i < coinsPerBatch; i++)
        {
            int randomIndex = Random.Range(0, coinPrefabs.Length);

            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);

            Vector3 position = new Vector3(randomX, randomY, 0f);

            GameObject newCoin = Instantiate(
                coinPrefabs[randomIndex],
                position,
                Quaternion.identity
            );

            Coin coinScript = newCoin.GetComponent<Coin>();

            coinScript.gameManager = gameManager;
            coinScript.coinSpawner = this;
        }
    }

    public void CoinCollected()
    {
        remainingCoins--;

        if (remainingCoins == 0 && !gameManager.IsGameOver())
        {
            SpawnBatch();
        }
    }
}

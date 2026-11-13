
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int targetScore = 1000;

    private int score = 0;
    private bool gameOver = false;

    public void AddScore(int points)
    {
        if (gameOver)
            return;

        score += points;

        Debug.Log("Score: " + score);

        if (score >= targetScore)
        {
            gameOver = true;
            Debug.Log("you won");
        }
    }

    public void Lose()
    {
        if (gameOver)
            return;

        gameOver = true;
        Debug.Log("you lose");
    }

    public bool IsGameOver()
    {
        return gameOver;
    }
}

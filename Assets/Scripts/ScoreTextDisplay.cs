using UnityEngine;
using UnityEngine.UI;

public class ScoreTextDisplay : MonoBehaviour
{
    [SerializeField] private Text scoreLabel;
    [SerializeField] private Text coinsLabel;

    private void Awake()
    {
        if (scoreLabel == null)
            scoreLabel = GetComponent<Text>();

        if (scoreLabel == null || coinsLabel == null)
            Debug.LogError("Assign the score and coins UI Text components.", this);
    }

    public void SetScore(int score)
    {
        if (scoreLabel != null)
            scoreLabel.text = "Score: " + score;
    }

    public void SetCoins(int coins)
    {
        if (coinsLabel != null)
            coinsLabel.text = "Coins: " + coins;
    }
}
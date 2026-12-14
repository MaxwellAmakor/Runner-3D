using UnityEngine;
using UnityEngine.UI;

public class ScoreTextDisplay : MonoBehaviour
{
    [SerializeField] private Text scoreLabel;

    private void Awake()
    {
        if (scoreLabel == null)
            scoreLabel = GetComponent<Text>();

        if (scoreLabel == null)
            Debug.LogError("Assign a UI Text component to ScoreTextDisplay.", this);
    }

    public void SetScore(int score)
    {
        if (scoreLabel != null)
            scoreLabel.text = "Score: " + score;
    }
}
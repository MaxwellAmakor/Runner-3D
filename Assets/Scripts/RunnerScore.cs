using System;
using UnityEngine;
using UnityEngine.Events;

public sealed class RunnerScore : MonoBehaviour
{
    [Serializable]
    public class ScoreChangedEvent : UnityEvent<int> { }

    [SerializeField, Min(0)] private int startingScore;
    [SerializeField] private ScoreChangedEvent onScoreChanged = new ScoreChangedEvent();

    public int CurrentScore { get; private set; }

    private void Awake()
    {
        CurrentScore = Mathf.Max(0, startingScore);
        onScoreChanged.Invoke(CurrentScore);
    }

    public void AddPoints(int points)
    {
        if (points <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(points), "Points must be greater than zero.");
        }

        CurrentScore += points;
        onScoreChanged.Invoke(CurrentScore);
    }
}

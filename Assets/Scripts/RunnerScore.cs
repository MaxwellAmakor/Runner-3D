using System;
using UnityEngine;
using UnityEngine.Events;

public sealed class RunnerScore : MonoBehaviour
{
    [Serializable]
    public class IntEvent : UnityEvent<int> { }

    [SerializeField, Min(0)] private int startingScore;
    [SerializeField] private IntEvent onScoreChanged = new IntEvent();
    [SerializeField] private IntEvent onCoinsChanged = new IntEvent();

    public int CurrentScore { get; private set; }
    public int CoinsCollected { get; private set; }

    private void Awake()
    {
        CurrentScore = Mathf.Max(0, startingScore);
        CoinsCollected = 0;

        onScoreChanged.Invoke(CurrentScore);
        onCoinsChanged.Invoke(CoinsCollected);
    }

    public void AddPoints(int points)
    {
        if (points <= 0)
            throw new ArgumentOutOfRangeException(nameof(points));

        CurrentScore += points;
        onScoreChanged.Invoke(CurrentScore);
    }

    public void CollectCoin(int points)
    {
        if (points <= 0)
            throw new ArgumentOutOfRangeException(nameof(points));

        CoinsCollected++;
        onCoinsChanged.Invoke(CoinsCollected);
        AddPoints(points);
    }
}
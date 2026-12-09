using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Goal : MonoBehaviour
{
    [Tooltip("True: questo goal e a destra e il punto va al giocatore di sinistra. False: goal a sinistra, punto al giocatore di destra.")]
    [SerializeField] private bool leftPlayerScores;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ball ball = other.GetComponent<Ball>();
        if (ball == null) return;

        ScoreManager scoreManager = FindAnyObjectByType<ScoreManager>();
        scoreManager.AddPoint(leftPlayerScores);

        if (scoreManager.IsGameOver) ball.Stop();
        else ball.ResetPosition();
    }
}

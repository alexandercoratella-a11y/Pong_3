using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI leftScoreText;
    [SerializeField] private TextMeshProUGUI rightScoreText;
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private int maxScore = 7;

    private int leftScore;
    private int rightScore;

    public bool IsGameOver { get; private set; }

    private void Start()
    {
        winnerText.gameObject.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if (!IsGameOver) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
        {
            Restart();
        }
    }

    public void AddPoint(bool leftPlayer)
    {
        if (IsGameOver) return;

        if (leftPlayer) leftScore++;
        else rightScore++;
        UpdateUI();

        if (leftScore >= maxScore || rightScore >= maxScore)
        {
            IsGameOver = true;
            string winner = leftPlayer ? "VINCE IL GIOCATORE SINISTRO" : "VINCE IL GIOCATORE DESTRO";
            winnerText.text = winner + "\nPREMI SPAZIO PER RIGIOCARE";
            winnerText.gameObject.SetActive(true);
        }
    }

    private void Restart()
    {
        leftScore = 0;
        rightScore = 0;
        IsGameOver = false;
        winnerText.gameObject.SetActive(false);
        UpdateUI();
        FindAnyObjectByType<Ball>().ResetPosition();
    }

    private void UpdateUI()
    {
        leftScoreText.text = leftScore.ToString();
        rightScoreText.text = rightScore.ToString();
    }
}

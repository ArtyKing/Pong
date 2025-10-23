using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Refs")]
    public Ball ball;
    public TextMeshProUGUI leftScoreText;
    public TextMeshProUGUI rightScoreText;

    [Header("Settings")]
    public float resetDelay = 0.25f;  // Faster reset

    private int leftScore = 0;
    private int rightScore = 0;

    public void ScoreLeft()  { leftScore++;  UpdateUI(); ResetRound(+1); } // ball goes to right
    public void ScoreRight() { rightScore++; UpdateUI(); ResetRound(-1); } // ball goes to left

    void UpdateUI()
    {
        if (leftScoreText)  leftScoreText.text  = leftScore.ToString();
        if (rightScoreText) rightScoreText.text = rightScore.ToString();
    }

    void ResetRound(int serveDirX)
    {
        if (ball) ball.LaunchAfterDelay(resetDelay, serveDirX);
    }
}

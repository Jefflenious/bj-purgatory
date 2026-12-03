using UnityEngine;
using TMPro;

public class GameView : MonoBehaviour
{
    public TMP_Text playerScoreText;
    public TMP_Text dealerScoreText;
    public TMP_Text resultText;

    public void ShowScores(int playerScore, int dealerScore)
    {
        playerScoreText.text = "Player Score: " + playerScore;
        dealerScoreText.text = "Dealer Score: " + dealerScore;
    }

    public void ShowOutcome(RoundOutcome outcome)
    {
        if (outcome == RoundOutcome.PlayerBust)
        {
            resultText.text = "Player busts! Dealer wins!";
        }
        else if (outcome == RoundOutcome.DealerBust)
        {
            resultText.text = "Dealer busts! Player wins!";
        }
        else if (outcome == RoundOutcome.PlayerWin)
        {
            resultText.text = "Player wins!";
        }
        else if (outcome == RoundOutcome.DealerWin)
        {
            resultText.text = "Dealer wins!";
        }
        else if (outcome == RoundOutcome.Push)
        {
            resultText.text = "It's a tie!";
        }
        else
        {
            resultText.text = "";
        }
    }
}

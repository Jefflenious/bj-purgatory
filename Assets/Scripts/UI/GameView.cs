using UnityEngine;
using TMPro;

public class GameView : MonoBehaviour
{
    public TMP_Text playerScoreText;
    public TMP_Text dealerScoreText;
    public TMP_Text resultText;
    public TMP_Text balanceText;

    public void ShowScores(int playerScore, int dealerScore, int balance)
    {
        playerScoreText.text = "Player Score: " + playerScore;
        dealerScoreText.text = "Dealer Score: " + dealerScore;
        balanceText.text     = "White Chips: "  + balance;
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

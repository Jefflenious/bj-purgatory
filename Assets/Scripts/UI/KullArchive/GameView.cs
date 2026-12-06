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

    public void ShowOutcome(HandStatus p)
    {
        if(p == HandStatus.Win)
            resultText.text = "Win!";
        else if(p == HandStatus.Lose)
            resultText.text = "Lose!";
        else if(p == HandStatus.Draw)
            resultText.text = "Push!";
        else
            resultText.text = "Game in Progress";
    } 
}

using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameView view;
    private Round round;

    void Start()
    {
        StartRound();
    }

    private void StartRound()
    {
        round = new Round();
        round.Start();
        RefreshView();
    }

    public void Hit()
    {
        round.Hit();
        RefreshView();
    }

    public void Stand()
    {
        round.Stand();
        RefreshView();
    }

    private void RefreshView()
    {
        int dealerScore = round.IsDealerHoleCardRevealed ? round.Dealer.GetScore() : round.Dealer.Cards[0].Value;
        int playerScore = round.Player.GetScore();

        view.ShowScores(playerScore, dealerScore);
        view.ShowOutcome(round.Outcome);
    }
}

using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameView view;
    private Round round;
    private BankManager Banker;
    void Start()
    {
        Banker = new BankManager();
        Banker.TransferChips(100000, ChipType.White);
        StartRound();
    }

    private void StartRound()
    {
        round = new Round();
        round.Start(Banker.ReceieveChips(100, ChipType.White));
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
    public void Next()
    {
        if(round.Outcome == RoundOutcome.InProgress)
            return;
        StartRound();
    }

    private void RefreshView()
    {
        int dealerScore = round.IsDealerHoleCardRevealed ? round.Dealer.GetScore() : round.Dealer.Cards[0].Value;
        int playerScore = round.Player.GetScore();

        view.ShowScores(playerScore, dealerScore, Banker.GetBalance(Banker.GetBank(ChipType.White)));
        view.ShowOutcome(round.Outcome);
    }
}

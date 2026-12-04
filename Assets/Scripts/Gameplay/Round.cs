public enum RoundOutcome
{
    InProgress,
    PlayerBust,
    DealerBust,
    PlayerWin,
    DealerWin,
    Push
}

public class Round
{
    private Deck deck;

    public Hand Player { get; private set; }
    public Hand Dealer { get; private set; }
    public bool IsPlayerTurn { get; private set; }
    public bool IsDealerHoleCardRevealed { get; private set; }
    public RoundOutcome Outcome { get; private set; }

    public void Start(int pot)
    {
        IsPlayerTurn = true;
        IsDealerHoleCardRevealed = false;
        Outcome = RoundOutcome.InProgress;

        deck = new Deck();
        deck.Shuffle();

        Player = new Hand();
        Dealer = new Hand();

        Player.Pot = pot;

        Player.AddCard(deck.DealCard());
        Player.AddCard(deck.DealCard());

        Dealer.AddCard(deck.DealCard());
        Dealer.AddCard(deck.DealCard());
    }

    public void Hit()
    {
        if (!IsPlayerTurn)
        {
            return;
        }

        Card card = deck.DealCard();

        if (card == null)
        {
            return;
        }

        Player.AddCard(card);

        if (Player.GetScore() > 21)
        {
            IsPlayerTurn = false;
            Outcome = RoundOutcome.PlayerBust;
        }
    }

    public void Stand()
    {
        if (!IsPlayerTurn)
        {
            return;
        }

        IsPlayerTurn = false;

        DealerTurn();
        DetermineWinner();
    }

    private void DealerTurn()
    {
        IsDealerHoleCardRevealed = true;

        while (Dealer.GetScore() < 17)
        {
            Card card = deck.DealCard();

            if (card == null)
            {
                break;
            }

            Dealer.AddCard(card);
        }
    }

    private void DetermineWinner()
    {
        int playerScore = Player.GetScore();
        int dealerScore = Dealer.GetScore();

        if (dealerScore > 21)
        {
            Outcome = RoundOutcome.DealerBust;
        }
        else if (playerScore > dealerScore)
        {
            Outcome = RoundOutcome.PlayerWin;
        }
        else if (dealerScore > playerScore)
        {
            Outcome = RoundOutcome.DealerWin;
        }
        else
        {
            Outcome = RoundOutcome.Push;
        }
    }
}

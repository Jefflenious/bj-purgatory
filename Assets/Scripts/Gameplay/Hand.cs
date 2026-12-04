using System.Collections.Generic;

public enum HandState
{
    Hard,
    Soft
}

public class Hand
{
    public List<Card> Cards { get; private set; }
    public HandState State { get; private set; }
    public int Pot;

    public Hand()
    {
        Cards = new List<Card>();
    }

    public void AddCard(Card card)
    {
        Cards.Add(card);
    }

    public void Clear()
    {
        Cards.Clear();
    }

    public int GetScore()
    {
        int score = 0;
        int aceCount = 0;

        foreach (Card card in Cards)
        {
            score += card.Value;

            if (card.Rank == CardRank.Ace)
            {
                aceCount++;
            }
        }

        // Change Aces from 11 to 1 if the score is too high
        while (score > 21 && aceCount > 0)
        {
            score -= 10;
            aceCount--;
        }

         State = aceCount > 0 ? HandState.Soft : HandState.Hard;

        return score;
    }
}

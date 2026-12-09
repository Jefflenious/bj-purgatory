using System.Collections.Generic;

public enum HardState
{
    Hard,
    Soft
}

public enum HandStatus
{Inactive, Active, Stand, Lose, Draw, Win}

public class Hand
{
    public List<Card> Cards { get; private set; }
    public HardState State { get; private set; }
    public List<Chip> Pot;
    public HandStatus Status;
    public int WinStreak;
    public bool FirstMove;
    public bool IsSplit;
    
    public Hand()
    {
        Cards = new List<Card>();
        Pot =  new List<Chip>();
    }

    public void AddCard(Card card)
    {
        if (card == null) return;
        Cards.Add(card);
    }
    public void RevealCard(Card c)
        {c.Hidden = false;}

    public void RevealHand()
        {foreach(Card c in Cards)
            RevealCard(c);}

    public void Clear()
        {Cards.Clear();}

    public void Win() {Status = HandStatus.Win; WinStreak++;}
    public void Lose() {Status = HandStatus.Lose; WinStreak = 0;}
    public void Draw() {Status = HandStatus.Draw; WinStreak = 0;}
    public void Stand() {Status = HandStatus.Stand;}

    public int GetScore(bool hiddenValue = false)
    {
        if (Cards == null || Cards.Count == 0 ) return 0;
        
        int score = 0;
        int aceCount = 0;

        foreach (Card card in Cards)
        {
            if(card.Hidden && !hiddenValue)
                continue;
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

         State = aceCount > 0 ? HardState.Soft : HardState.Hard;

        return score;
    }
}

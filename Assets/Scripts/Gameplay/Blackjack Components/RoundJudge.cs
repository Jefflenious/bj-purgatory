using System.Collections.Generic;
using UnityEngine;

public class RoundJudge
{
    public Rules Rules;

    #region Score Calculations
    public Score GetScore(Hand hand, bool countHidden = false)
    {
        int total = 0;
        int aces = 0;

        foreach (Card card in hand.ListCards())
        {
            if (card.Hidden && !countHidden) continue;
            if (card.Rank == CardRank.Ace)
            {
                aces++;
                total += 1;
            }
            else
                total +=  card.Value;
        }
        
        int softness = 0;

        while (aces > 0 && total + 10 <= Rules.BustNumber)
        {
            total += 10;
            softness++;
            aces--;
        }
        
        return new Score(total, softness);
        
    }
    public bool BustCheck(Score score)
    {
        if (score.Total > Rules.BustNumber)
            return true;
        return false;
    }

    public bool CheckBlackJack(Score score, Hand player)
    {
        int cardCount = player.ListCards().Count;
        
        if (score.Total == Rules.BustNumber && 
            cardCount == Rules.PlayerStartingCards && 
            !player.IsDealer)
            return true;
        
        if (score.Total == Rules.BustNumber && 
            cardCount == Rules.DealerStartingCards && 
            player.IsDealer)
            return true;
        
        return false;
    }

    #endregion
    
}

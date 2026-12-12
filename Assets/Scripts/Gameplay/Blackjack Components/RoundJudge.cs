using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class RoundJudge
{
    public Rules Rules;

    #region Score Calculations
    // Reminder 0 = none, 1 = win, 2 = bj, 3 = lose, 4 = draw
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
    public bool CapCheck(Score score)
    {
        if (score.Total == Rules.BustNumber)
            return true;
        return false;
    }
    public bool CheckBlackJack(Score score, Hand player)
    {
        int cardCount = player.ListCards().Count;
        
        if (score.Total == Rules.BustNumber && 
            cardCount == StartingCards(player))
            return true;
        
        return false;
    }
    public bool CheckFresh(Hand player)
    {
        int startingHand = player.IsDealer? Rules.DealerStartingCards : Rules.PlayerStartingCards;
        return player.ListCards().Count == startingHand;
    }
    public int StartingCards(Hand player)
    {
        return player.IsDealer ? Rules.DealerStartingCards : Rules.PlayerStartingCards;
    }

    public HandOutcome Compare(Score player, Score dealer)
    {
        int playerScore = player.Total;
        int dealerScore = dealer.Total;
        
        if (playerScore < dealerScore)
            return HandOutcome.Lose;
        if (playerScore == dealerScore)
            return HandOutcome.Draw;
        if (playerScore > dealerScore)
            return HandOutcome.Win;
        return HandOutcome.None;
    }
    #endregion

    #region Judge Logic
    public bool DealerHasBlackjack(Hand dealer) => CheckBlackJack(GetScore(dealer), dealer);
    public bool PlayerHasBlackjack(Hand player) => CheckBlackJack(GetScore(player), player);
    public bool AnyPlayerHasBlackjack(List<Hand> players)
    {
        foreach (var player in players)
        {
            Score score = GetScore(player, true);
            if (CheckBlackJack(score, player))
                return true;
        }
        return false;
    }

    public bool BlackjackInstaWins(Hand player) => player.IsDealer? Rules.DealerBlackjackInstaShow : Rules.PlayerBlackjackTriggerWin;
    public bool PlayerBlackjackForAll() => Rules.PlayerBlackjackForAll;
    public bool CanBeContested(Hand player) => player.IsDealer? Rules.DealerBlackjackNoContest : Rules.PlayerBlackjackNoContest;
    #endregion
    
    #region Judgement Functions

    public void ChangeOutcome(List<Hand> hands, HandOutcome outcome)
    {
        foreach (Hand hand in hands)
            hand.Outcome = outcome;
    }    
    public void ChangeOutcome(Hand hand, HandOutcome outcome)
    {
            hand.Outcome = outcome;
    }
    public void FreshHandCheck(Hand hand)
    {
        if (!BlackjackInstaWins(hand))
            return;
        Score score = GetScore(hand, true);
        if (CheckBlackJack(score, hand))
            ChangeOutcome(hand, HandOutcome.Blackjack);
    }
    public void HandCheck(Hand hand)
    {
        if (StartingCards(hand) == hand.ListCards().Count)
            FreshHandCheck(hand);
        
    }
    
    #endregion
    
    
}

using System;

public enum HardOrSoft {Soft, Hard}

[Serializable]
public class BlackjackRules
{
    // Game Rules
    public int DeckAmount = 4;
    public bool DeckShuffle = true;
    public float NormalWinPayout = 2f;
    public float BlackjackWinPayout = 2.5f;
    public float PushPayout = 1f;
    public float LossPayout = 0f;
    public float LoserTaxPercent = 0.2f;
    public int LoserTaxQuota = 1;
    public int WinStreakQuota = 0;


    // Round Start Rules
    public int PlayerStartingCards = 2;
    public int DealerStartingCards = 2;
    public int PlayerStartingHiddenCards = 0;
    public int DealerStartingHiddenCards = 1;


    // Blackjack Exception Rules
    public bool DealerBlackjackInstaShow = true;
    public bool PlayerBlackjackTriggerWin = true;
    public bool DealerBlackjackNoContest = false;
    public bool PlayerBlackjackNoContest = false;
    public bool PlayerBlackjackForAll    = false;


    // Player Rules
    public int PlayerDrawPerHit = 1;
    public bool CanDouble = true;
    public bool CanSplit = true;
    public bool CanDoubleAfterSplit = true;


    // Win Condition Rules
    public int BustNumber = 21;
    public bool DealerCantBust = false;
    public bool BlackjackOnly = false;
    public bool BustNumberOnly = false;


    // Dealer Rules
    public int DealerDrawPerHit = 1;
    public int DealerStandsOn = 17;
    public bool DealerStandsOnSoft = false;
    public bool DealerIgnoresStandLimit = false;
    public bool DealerStandsOnWin = false;
    
    // Speed Rules
    public float DrawDelay = 0.4f;
    public float ActionDelay = 0.2f;
}

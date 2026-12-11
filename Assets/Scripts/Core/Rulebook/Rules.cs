using System;
using UnityEngine;

public enum HardOrSoft {Soft, Hard}

[CreateAssetMenu(fileName = "Rules", menuName = "Core/Rules")]
public class Rules : ScriptableObject
{
    
    [Header("General Settings")]
    public int DeckAmount = 4;
    public bool DeckShuffle = true;
    public float NormalWinPayout = 2f;
    public float BlackjackWinPayout = 2.5f;
    public float PushPayout = 1f;
    public float LossPayout = 0f;
    public float LoserTaxPercent = 0.2f;
    public int LoserTaxQuota = 1;
    public int WinStreakQuota = 0;

    [Header("Start Settings")]
    public int PlayerStartingCards = 2;
    public int DealerStartingCards = 2;
    public int PlayerStartingHiddenCards = 0;
    public int DealerStartingHiddenCards = 1;

    [Header("Blackjack Settings")]
    public bool DealerBlackjackInstaShow = true;
    public bool PlayerBlackjackTriggerWin = true;
    public bool DealerBlackjackNoContest = false;
    public bool PlayerBlackjackNoContest = false;
    public bool PlayerBlackjackForAll    = false;

    [Header("Player Settings")]
    public int PlayerDrawPerHit = 1;
    public bool CanDouble = true;
    public bool CanSplit = true;
    public bool CanDoubleAfterSplit = true;
    
    [Header("Win Condition Settings")]
    public int BustNumber = 21;
    public bool DealerCantBust = false;
    public bool BlackjackOnly = false;
    public bool BustNumberOnly = false;
    
    [Header("Dealer Settings")]
    public int DealerDrawPerHit = 1;
    public int DealerStandsOn = 17;
    public bool DealerStandsOnSoft = false;
    public bool DealerIgnoresStandLimit = false;
    public bool DealerStandsOnWin = false;
    
    [Header("Speed Settings")]
    public float DrawDelay = 0.4f;
    public float ActionDelay = 0.2f;
}

using System;
using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;
public enum HandOutcome { None, Win, Blackjack, Lose, Draw }
public enum HandState { Inactive, Active, Stand, Bust }

public class Hand
{
    #region Variables & Construct
    // Hand only works with this variable
    public List<Card> Cards;
    
    // The rest are just for data storage
    public HandOutcome Outcome;
    public HandState Status;
    public Chip Pot;
    public int WinStreakCount;
    public bool FirstMove;
    public bool IsSplit;
    public bool IsDealer;
    public event Action<Hand> Changed;

    public Hand()
    {
        Cards = new List<Card>();
        Pot = new Chip();
    }
    #endregion

    #region Card Control Functions
    public void GetCard(Card card)
    {
        Cards.Add(card);
        Changed?.Invoke(this);
    }
    public Card LoseCard(Card card)
    {
        if(Cards.Remove(card))
            Changed?.Invoke(this);
        return card;
    }
    public Card LoseCard(int index)
    {
        Card card = Cards[index];
        Cards.RemoveAt(index);
        Changed?.Invoke(this);
        return card;
    }
    public void Clear()
    {
        // DO NOT USE THIS
        Cards.Clear();
    }
    public List<Card> ListCards()
    {
        return Cards;
    }
    #endregion

    #region Hidden Card Functions
    public void RevealCard(Card card)
    {
        card.Hidden = false;
    }
    public void RevealHand()
    {
        foreach (var card in Cards)
        {
            RevealCard(card);
        }
    }
    #endregion
    
}

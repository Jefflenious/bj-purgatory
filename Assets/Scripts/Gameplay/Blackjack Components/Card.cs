using UnityEngine;

public enum CardSuit
{Club, Diamond, Heart, Spade}

public enum CardRank
{
    Ace, Two, Three, Four, 
    Five, Six, Seven, Eight, 
    Nine, Ten, Jack, Queen, King
}

public class Card
{
    public CardSuit Suit;
    public CardRank Rank;
    public int Value;
    public bool Hidden;
    
    public Card(CardSuit suit, CardRank rank, int value)
    {
        Suit = suit;
        Rank = rank;
        Value = value;
        Hidden = false;
    }
}


public enum CardSuit
{
    Clubs,
    Diamonds,
    Hearts,
    Spades
}

public enum CardRank
{
    Ace,
    Two,
    Three,
    Four,
    Five,
    Six,
    Seven,
    Eight,
    Nine,
    Ten,
    Jack,
    Queen,
    King
}

public class Card
{
    public CardSuit Suit { get; }
    public CardRank Rank { get; }
    public int Value { get; }
    public bool Hidden;

    public Card(CardSuit suit, CardRank rank, int value)
    {
        Suit = suit;
        Rank = rank;
        Value = value;
        Hidden = false;
    }
}

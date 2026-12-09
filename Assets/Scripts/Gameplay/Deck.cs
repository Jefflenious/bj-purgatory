using System.Collections.Generic;
using System;

public class Deck
{
    public List<Card> Cards { get; private set; }
    public int CutCard;
    public bool DeckExpired;
    public Deck()
    {
        Cards = new List<Card>();
        DeckExpired = true;
    }

    public void CreateNewDeck(int deckSize = 4)
    {
        for(int i = 0 ; i < deckSize; i++)
            foreach (CardSuit suit in System.Enum.GetValues(typeof(CardSuit)))
            {
                foreach (CardRank rank in System.Enum.GetValues(typeof(CardRank)))
                {
                    int value = GetCardValue(rank);

                    Card card = new Card(suit, rank, value);

                    Cards.Add(card);
                }
            }

        DeckExpired = false;
        AssignCutCard();
    }

    private void AssignCutCard()
    {
        CutCard = (int)(Cards.Count / 0.25);
    }

    private int GetCardValue(CardRank rank)
    {
        if (rank == CardRank.Ace)
            return 11;

        if (rank == CardRank.Jack ||
            rank == CardRank.Queen ||
            rank == CardRank.King)
            return 10;

        if (Cards.Count < CutCard)
            DeckExpired = true;

        return (int)rank + 1;
    }

    public void Shuffle()
    {
        for (int i = Cards.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);

            Card temp = Cards[i];

            Cards[i] = Cards[randomIndex];

            Cards[randomIndex] = temp;
        }
    }

    public Card DealCard(bool hide = false)
    {
        if (Cards.Count == 0)
            return null;
            
        Card card = Cards[0];
        if (hide) {card.Hidden = true;}
        Cards.RemoveAt(0);
        return card;
    }

    public void RecieveCard(Card card)
    {
        Cards.Add(card);
    }
    public void RecieveCard(List<Card> cards)
    {
        foreach (Card card in cards)
            Cards.Add(card);
    }
}

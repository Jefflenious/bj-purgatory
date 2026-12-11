using UnityEngine;

[CreateAssetMenu(
    fileName = "CardSprites",
    menuName = "Game/Card Sprites"
)]
public class CardSprites : ScriptableObject
{
    public Sprite[] cardSprites;
    public Sprite cardBackSprite;

    public Sprite GetSprite(Card card)
    {
        int suitIndex = (int)card.Suit;
        int rankIndex = (int)card.Rank;

        int spriteIndex = (suitIndex * 13) + rankIndex;

        return cardSprites[spriteIndex];
    }
}
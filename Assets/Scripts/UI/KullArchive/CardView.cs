
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public Image cardImage;
    public CardSprites cardSprites;

    public void SetCard(Card card)
    {
        cardImage.sprite = cardSprites.GetSprite(card);
    }

    public void SetCardBack(Sprite cardBackSprite)
    {
        cardImage.sprite = cardBackSprite;
    }
}

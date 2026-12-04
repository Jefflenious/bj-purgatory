using UnityEngine;

public class CardViewManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform playerHandContainer;
    [SerializeField] private Transform dealerHandContainer;
    [SerializeField] private Sprite cardBackSprite;

    public void ShowCard(Card card, bool isPlayerCard)
    {
        Transform container = isPlayerCard
            ? playerHandContainer
            : dealerHandContainer;

        GameObject cardObject = Instantiate(cardPrefab, container);

        CardView cardView = cardObject.GetComponent<CardView>();

        cardView.SetCard(card);
    }

    private void ShowCardBack(bool isPlayerCard)
    {
        Transform container = isPlayerCard
            ? playerHandContainer
            : dealerHandContainer;

        GameObject cardObject = Instantiate(cardPrefab, container);

        CardView cardView = cardObject.GetComponent<CardView>();

        cardView.SetCardBack(cardBackSprite);
    }

    public void ShowStartingHands(Round round)
    {
        ClearDisplayedHands();

        ShowCard(round.Players[0].Cards[0], true);
        ShowCard(round.Players[0].Cards[1], true);

        ShowCard(round.Dealer.Cards[0], false);
        ShowCardBack(false);
    }

    private void ClearDisplayedHands()
    {
        foreach (Transform card in playerHandContainer)
        {
            Destroy(card.gameObject);
        }

        foreach (Transform card in dealerHandContainer)
        {
            Destroy(card.gameObject);
        }
    }

    public void RevealDealerHoleCard(Card card)
    {
        CardView[] dealerCards = dealerHandContainer.GetComponentsInChildren<CardView>();

        if (dealerCards.Length < 2)
            return;

        dealerCards[1].SetCard(card);
    }
}
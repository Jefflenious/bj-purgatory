using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using TMPro;
using UnityEditor.Search;

public class TableUI : MonoBehaviour
{
    #region Variables, Awake and Bind
    [Header("Table Prop Prefabs")] // Objects that need to be rendered
    [SerializeField] public GameObject containerPrefab;
    [SerializeField] private GameObject potPrefab;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private CardSprites cardSprites;


    [Header("Names")] // Placeholder names that need to be called
    [SerializeField] private string DealerSectionName;
    [SerializeField] private string PlayerSectionName;
    [SerializeField] private string potAnchorName;
    [SerializeField] private string cardGroupName;
    [SerializeField] private string countAnchorName;

    [Header("Positions")] // Position values that can be adjusted in inspector
    [SerializeField] private float distance = -800f;
    [SerializeField] private float arc = 140f;
    [SerializeField] private int playerCount = 7;
    [SerializeField] private Vector2 _dOffset;
    
    // Every object contained and processed within the code
    private List<GameObject> _playerContainers;
    private GameObject _dealerContainer;
    private GameObject _pSection;
    private GameObject _dSection;
    
    private GameManager _gameManager;
    private TableManager _tableManager;
    private List<PlayerHand> _playerHands;

    public event System.Action<Hand> HandClicked;
    public event System.Action<Card> CardClicked;

    private class PlayerHand
    {
        // Default Static Items
        public Hand Hand;
        public GameObject Root;
        public List<Transform> CardAnchors;
        public Transform PotAnchor;
        public Transform CountAnchor;
        public TMP_Text PotText;
        public TMP_Text CountText;
        
        // Items within the Container
        public Dictionary<Card, GameObject> Cards = new Dictionary<Card, GameObject>();
        public GameObject PotChips;
    }
    void Awake()
    { 
        _pSection = GameObject.Find(PlayerSectionName);
        _dSection = GameObject.Find(DealerSectionName);
    }

    public void BindToTable(TableManager newTable)
    {
        if (_tableManager != null)
        {
            _tableManager.TableUpdate -= RefreshTable;
        }
        
        _tableManager = newTable;
        _tableManager.TableUpdate += RefreshTable;
        InitializeNewTable();
    }
    #endregion

    #region Player/Dealer Position Calculator
    float AdjustArcForPlayercount(float arc, int pCount)
    {
        // This is hard coded to be capped at 7 players
        // Can replace 7 with max player count if truly needed
        float angle = arc;
        angle = angle / 7;
        pCount = pCount > 7 ? 7 : pCount;
        return angle * pCount;
    }
    
    Vector2 CalculateOffset(float angle, float dis)
    {
        float rad = angle * Mathf.Deg2Rad;
        float offsetX = dis * Mathf.Sin(rad);
        float offsetY = dis * Mathf.Cos(rad);
        return new Vector2(offsetX, offsetY);
    }

    void InitializePlayerContainers(float angle, float dis, int players)
    {
        int pCount = players;
        float newAngle = AdjustArcForPlayercount(angle, pCount);
        float angPerPlayer = newAngle / pCount;
        float startingAngle = -newAngle / 2f + angPerPlayer / 2f;
        _playerContainers = new List<GameObject>();
        for (int i = 0; i < pCount; i++)
        {
            GameObject pContainer = Instantiate(containerPrefab, _pSection.transform);
            RectTransform rt = pContainer.GetComponent<RectTransform>();
            rt.anchoredPosition = CalculateOffset(startingAngle + i * angPerPlayer, dis);
            rt.localRotation = Quaternion.Euler(0f, 0f, -(startingAngle + i * angPerPlayer));
            _playerContainers.Add(pContainer);
        }
    }

    void InitializeDealerContainers()
    {
        if (_dealerContainer != null)
        {
            Destroy(_dealerContainer);
        }
        
        _dealerContainer = Instantiate((containerPrefab), _dSection.transform);
        _dealerContainer.GetComponent<RectTransform>().anchoredPosition = - _dOffset;
    }

    void ShutDownAllCurrentContainers()
    {
        if (_playerContainers != null)
        {
            foreach (var player in _playerContainers)
            {
                if(player != null)
                    Destroy(player);
            }
            _playerContainers.Clear();
        }

        if (_dealerContainer != null)
        {
            Destroy(_dealerContainer);
        }
    }

    void RestartPlayerContainers(int newPlayerCount)
    {
        ShutDownAllCurrentContainers();
        InitializePlayerContainers(arc, distance, newPlayerCount);
    }
    #endregion

    #region Process Data Functions

    void EstablishHands()
    {
        _playerHands = new List<PlayerHand>();
        _playerHands.Add(InitiateHand(_dealerContainer, _tableManager.Dealer));

        for (int i = 0; i < _playerContainers.Count; i++)
        {
          _playerHands.Add(InitiateHand(_playerContainers[i], _tableManager.Players[i]));
        }
        
    }

    PlayerHand InitiateHand(GameObject hand, Hand referredHand)
    {
        PlayerHand newHand = new PlayerHand();
        
        newHand.Root = hand;
        newHand.Hand = referredHand;
        Transform cardAnchor = newHand.Root.transform.Find(cardGroupName);
        newHand.CardAnchors = new List<Transform>();
        for (int i = 0; i < cardAnchor.childCount; i++)
        {
            newHand.CardAnchors.Add(cardAnchor.GetChild(i));
        }
        newHand.PotAnchor = newHand.Root.transform.Find(potAnchorName);
        newHand.CountAnchor = newHand.Root.transform.Find(countAnchorName);
        newHand.PotText = newHand.PotAnchor.GetComponentInChildren<TMP_Text>();
        newHand.CountText = newHand.CountAnchor.GetComponentInChildren<TMP_Text>();
        
        Button HandClickArea = newHand.Root.GetComponent<Button>();
        if (HandClickArea != null && _tableManager.Dealer != referredHand)
            HandClickArea.onClick.AddListener(() 
                => HandClicked?.Invoke(referredHand));  
        
        return newHand;
    }

    #endregion
    
    #region Communication/Refresh Functions

    void InitializeNewTable()
    {
        RestartPlayerContainers(_tableManager.Players.Count);
        InitializeDealerContainers();
        EstablishHands();
        
        RefreshTable();
    }
    
    void RefreshTable()
    {
        if (_playerContainers.Count != _tableManager.Players.Count)
        {
            RestartPlayerContainers(_tableManager.Players.Count);
            EstablishHands();
        }

        foreach (var hand in _playerHands)
        {
            RefreshHand(hand);
        }
    }

    void RefreshHand(PlayerHand handToRefresh)
    {
        // Check Removed Cards
        List<Card> removedCard =  new List<Card>();
        foreach (Card card in handToRefresh.Cards.Keys)
        {
            if (!handToRefresh.Hand.Cards.Contains(card))
                removedCard.Add(card);
        }

        // Destroy Removed Cards
        foreach (var card in removedCard)
        {
            Destroy(handToRefresh.Cards[card]);
            handToRefresh.Cards.Remove(card);
        }

        // Refresh Cards
        for (int i = 0; i < handToRefresh.Hand.Cards.Count; i++)
        {
            Card card = handToRefresh.Hand.Cards[i];
            Transform anchor = handToRefresh.CardAnchors[Mathf.Min(i, handToRefresh.CardAnchors.Count - 1)];

            if (!handToRefresh.Cards.TryGetValue(card, out GameObject obj))
            {
                obj = Instantiate(cardPrefab, anchor);
                handToRefresh.Cards.Add(card, obj);
            }
            
            obj.transform.SetParent(anchor, false);
            obj.GetComponentInChildren<Image>().sprite =
                card.Hidden ? cardSprites.cardBackSprite 
                    : cardSprites.GetSprite(card);
        }
        
        // Refresh All Numbers
        RefreshCardCountText(handToRefresh);
        RefreshPot(handToRefresh);
    }

    void RefreshPot(PlayerHand handToRefresh)
    {
        List<Chip> pot = handToRefresh.Hand.Pot;
        Transform potAnchor = handToRefresh.PotAnchor.transform;
        bool hasPot = pot != null && pot.Count > 0;
        
        // If there is no pot clear the text and disable anchor
        potAnchor.gameObject.SetActive(hasPot);
        handToRefresh.PotText.text = hasPot ? pot.Count.ToString(): "";

        // Destroy Chip if there is no pot and a chip exist
        if (!hasPot)
        {
            if (handToRefresh.PotChips != null)
            {
                Destroy(handToRefresh.PotChips);
                handToRefresh.PotChips = null;
            }
            return;
        }
        
        // Otherwise create the chip
        if (handToRefresh.PotChips == null)
            handToRefresh.PotChips = Instantiate(potPrefab, handToRefresh.PotAnchor.transform);
    }

    void RefreshCardCountText(PlayerHand handToRefresh)
    {
        TMP_Text text = handToRefresh.CountText;
        text.text = handToRefresh.Hand.GetScore().ToString();
        
        HandStatus status = handToRefresh.Hand.Status;
        if (_tableManager.SelectedPlayer == handToRefresh.Hand
            && _tableManager.GameInstance.Status == GameStates.PlayersTurn)
        {
            text.color = Color.lightBlue;
            return;
        }
        
        if (_tableManager.GameInstance.Status == GameStates.AwaitingBet)
            text.gameObject.SetActive(false);
        else
            text.gameObject.SetActive(true);
            
        switch (status)
        {
            case HandStatus.Active:
                text.color = Color.white;
                break;
            case HandStatus.Lose:
                text.color = Color.red;
                break;
            case HandStatus.Win:
                text.color = Color.green;
                break;
            case HandStatus.Draw:
                text.color = Color.yellow;
                break;
            case HandStatus.Stand:
                text.color = Color.darkOrange;
                break;
        }
    }

    #endregion

}

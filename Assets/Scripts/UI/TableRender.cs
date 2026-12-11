using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering;
using System.Collections.Generic;
using UnityEngine.AdaptivePerformance;
using TMPro;

public class TableRender : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private GameObject containerPrefab;
    [SerializeField] private GameObject potPrefab;
    [SerializeField] private CardSprites cardSprites;
    [SerializeField] private string cardAnchorsName = "cardGroup";
    [SerializeField] private string potTextName = "potText";
    [SerializeField] private string potAnchorName = "potAnchor";
    [SerializeField] private string countTextName = "countText";
    [SerializeField] private Canvas canvas;
    [SerializeField] private List<Vector2> playerPositions;
    [SerializeField] private List<Vector2> anchorPositions;
    
    private TableManager _table;
    private readonly List<Seat> _seats = new List<Seat>();
    public event System.Action<int> SeatClicked;

    private class Seat
    {
        public GameObject Root;
        public Transform[] Anchors;
        public Dictionary<Card, GameObject> Cards = new Dictionary<Card, GameObject>();
        public GameObject PotChip;
    }
    
    
    public void Bind(TableManager table)
    {
        if (_table != null) _table.TableUpdate -= Refresh;
        _table = table;
        _table.TableUpdate += Refresh;
        Refresh();
    }

    void Refresh()
    {
        if (_seats.Count != _table.Players.Count + 1)
            InitiateSeats();

        RefreshSeat(_seats[0], _table.Dealer);
        for (int i = 0; i < _table.Players.Count; i++)
            RefreshSeat(_seats[i + 1], _table.Players[i]);
    }

    void InitiateSeats()
    {
        foreach (Seat seat in _seats)
        {
            _seats.Clear();
        }

        for (int i = 0; i < _table.Players.Count + 1; i++)
        {
            Seat seat = new Seat();
            seat.Root = Instantiate(containerPrefab, canvas.transform);
            seat.Root.GetComponent<RectTransform>().anchoredPosition = playerPositions[i];
            
            Transform pos = seat.Root.transform.Find(cardAnchorsName);
            
            seat.Anchors = new Transform[pos.childCount];
            for (int y = 0; y < pos.childCount; y++)
                seat.Anchors[y] = pos.GetChild(y);
            int seatIndex = i;                                   
            if (seatIndex > 0)                                   
            {
                Button btn = seat.Root.GetComponent<Button>();
                if (btn == null)
                    Debug.LogError("Container prefab has no Button on its root");
                else
                    btn.onClick.AddListener(() => SeatClicked?.Invoke(seatIndex - 1));
            }
            _seats.Add(seat);
        }
    }

    void RefreshSeat(Seat seat, Hand player)
    {
        List<Card> gone = new List<Card>();
        foreach (Card c in seat.Cards.Keys)
            if (!player.Cards.Contains(c)) gone.Add(c);
        foreach (Card c in gone)
        {
            Destroy(seat.Cards[c]);
            seat.Cards.Remove(c);
        }

        for (int i = 0; i < player.Cards.Count; i++)
        {
            Card card = player.Cards[i];
            Transform anchor = seat.Anchors[Mathf.Min(i, seat.Anchors.Length - 1)];

            if (!seat.Cards.TryGetValue(card, out GameObject obj))
            {
                obj = Instantiate(cardPrefab, anchor);
                seat.Cards[card] = obj;
            }
            obj.transform.SetParent(anchor, false);
            obj.GetComponentInChildren<Image>().sprite = card.Hidden ? cardSprites.cardBackSprite : cardSprites.GetSprite(card);
        }
        
        // Counts and Pot here
        TMP_Text pPotText = FindText(seat.Root, potTextName);
        TMP_Text pCountText = FindText(seat.Root, countTextName);
        GameObject pPotAnchor = seat.Root.transform.Find(potAnchorName).gameObject;
        if (player.Status == HandStatus.Active)
            pCountText.color = Color.white;
        else if  (player.Status == HandStatus.Stand)
            pCountText.color = Color.lightGray;
        else if (player.Status == HandStatus.Lose)
            pCountText.color = Color.red;
        else if  (player.Status == HandStatus.Win)
            pCountText.color = Color.green;
        else if (player.Status == HandStatus.Draw)
            pCountText.color = Color.yellow;
        
        if (_table.SelectedPlayer == player && 
            _table.SelectedPlayer.Status == HandStatus.Active)
            pCountText.color = Color.deepSkyBlue;
        
        if (pPotText != null)
        {
            if (player.Pot.Count == 0)
            {
                pPotText.text = "";
                if (seat.PotChip != null)
                {
                    Destroy(seat.PotChip);
                    pPotAnchor.SetActive(false);
                    seat.PotChip = null;
                }
            }
            else
            {
                pPotText.text = player.Pot.Count.ToString();
                if (seat.PotChip == null)
                {
                    seat.PotChip = Instantiate(potPrefab, seat.Root.transform.Find(potAnchorName));
                    pPotAnchor.SetActive(true);
                }
            }
        }
        if (pCountText != null)
        {
            if(player.GetScore() == 0)
                pCountText.text = "";
            else 
                pCountText.text = player.GetScore().ToString();
            
        }
    }
    TMP_Text FindText(GameObject root, string objectName)
    {
        foreach (TMP_Text t in root.GetComponentsInChildren<TMP_Text>(true))
            if (t.name == objectName) return t;

        Debug.LogError("No TMP_Text on an object named '" + objectName + "' under " + root.name);
        return null;
    }
}

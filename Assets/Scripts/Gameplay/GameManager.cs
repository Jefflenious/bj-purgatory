using Unity.VisualScripting;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameView view;
    private BankManager _banker;
    private TableManager _table;
    [SerializeField] private CardViewManager cardViewManager;
    void Start()
    {
        _table = new TableManager(ChipType.White);
        _banker = new BankManager();
        _banker.CreateTokens(100, ChipType.White);
    }

    void Update()
    {
        _table.Tick(Time.deltaTime);
    }

    public void Hit()
    {
        _table.PlayerHit();
        RefreshView();
    }

    public void Stand()
    {
        _table.PlayerStand();
        RefreshView();
    }

    public void Next()
    {
        List<Chip> bet = new List<Chip>();
        bet = _banker.TransferChips(1,  ChipType.White);
        _table.NewRound(bet);
        RefreshView();
    }
    public void RefreshView()
    {
        HandStatus pstatus = _table.GetPlayerState();
        List<int> scores = _table.GetPlayerScores();

        view.ShowScores(scores[1], scores[0], _banker.GetBalance(ChipType.White));
        view.ShowOutcome(pstatus);
    }
}

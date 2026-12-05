using Unity.VisualScripting;
using System.Collections.Generic;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameView view;
    private BankManager Banker;
    private TableManager table;
    [SerializeField] private CardViewManager cardViewManager;
    void Start()
    {
        table = new TableManager(ChipType.White);
        Banker = new BankManager();
    }

    private void StartRound()
    {
        table.NewRound(Banker.TransferChips(100, ChipType.White));
        // cardViewManager.ShowStartingHands(table.GameInstance);
        RefreshView();
    }

    public void Hit()
    {
        table.PlayerHit();
        RefreshView();
    }

    public void Stand()
    {
        table.PlayerStand();
        RefreshView();
    }
    public void Next()
    {
        Chip c = new Chip(ChipType.White);
        List<Chip> cl = new List<Chip>();
        cl.Add(c);
        table.NewRound(cl);
        RefreshView();
    }
    public void RefreshView()
    {
        Banker.ReceieveChips(table.GameInstance.CollectPot());
        HandStatus pstatus = table.GetPlayerState();
        List<int> scores = table.GetPlayerScores();

        view.ShowScores(scores[1], scores[0], Banker.GetBalance(ChipType.White));
        view.ShowOutcome(pstatus);
    }
}

using Unity.VisualScripting;
using System.Collections.Generic;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameView view;
    private BankManager Banker;
    private TableManager table;
    private List<Chip> testChips;
    [SerializeField] private CardViewManager cardViewManager;
    void Start()
    {
        testChips = new List<Chip>();
        for(int i = 0; i < 10000; i++)
        {testChips.Add(new Chip(ChipType.White));}
        table = new TableManager(ChipType.White);
        Banker = new BankManager();
        Banker.ReceieveChips(testChips);
    }

    private void StartRound()
    {
        table.NewRound();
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
        table.NewRound();
        RefreshView();
    }
    public void RefreshView()
    {
        HandStatus pstatus = table.GetPlayerState();
        List<int> scores = table.GetPlayerScores();

        view.ShowScores(scores[1], scores[0], Banker.GetBalance(ChipType.White));
        view.ShowOutcome(pstatus);
    }
}

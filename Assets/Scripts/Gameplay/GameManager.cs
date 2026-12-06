using Unity.VisualScripting;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameView view;
    private BankManager _banker;
    private List<TableManager> _tables;
    private TableManager _selectedtable;
    [SerializeField] private UIMaster _ui;
    [SerializeField] private CardViewManager cardViewManager;
    void Start()
    {
        _tables = new List<TableManager>();
        TableManager whitetable = new TableManager(ChipType.White);
        _tables.Add(whitetable);
        _selectedtable = _tables[0];
        _banker = new BankManager();
        _banker.CreateTokens(100, ChipType.White);
        _ui.InitiateUI(_banker, _selectedtable);
    }

    void Update()
    {
        foreach (TableManager t in _tables) t.Tick(Time.deltaTime);
    }

    public void Hit()
    {
        _selectedtable.PlayerHit();
    }

    public void Stand()
    {
        _selectedtable.PlayerStand();
    }

    public void Next()
    {
        List<Chip> bet = new List<Chip>();
        bet = _banker.TransferChips(1,  ChipType.White);
        _selectedtable.NewRound(bet);
    }


    public void PullTableUpdates()
    {
        
    }
}

using Unity.VisualScripting;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BlackjackRules rules = new BlackjackRules();
    private BankManager _banker;
    private List<TableManager> _tables;
    private TableManager _selectedtable;
    [SerializeField] private UIMaster _ui;
    void Start()
    {
        _tables = new List<TableManager>();
        TableManager whitetable = new TableManager(ChipType.White, rules);
        _tables.Add(whitetable);
        _selectedtable = _tables[0];
        _banker = new BankManager();
        _banker.CreateTokens(100, ChipType.White);
        _ui.InitiateUI(_banker, _selectedtable);
        _selectedtable.CallBank += _banker.Called;
        _ui.PlayerSeatClicked += OnSeatClicked;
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
        _selectedtable.NewRound();
    }
    private void OnSeatClicked(int playerIndex)
    {
        _selectedtable.GetClick(playerIndex);
    }

    public void PullTableUpdates()
    {
        
    }
}

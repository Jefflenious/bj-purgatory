using System;
using Unity.VisualScripting;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private BankManager _banker;
    private List<TableManager> _tables;
    private TableManager _selectedtable;
    [SerializeField] private UIMaster _ui;
    [SerializeField] private GameCore _gameCore;
    [SerializeField] private RunManager _runManager;

    private void Awake()
    {
        if (_gameCore == null)
        {
            _gameCore = new GameObject("GameCore").AddComponent<GameCore>();
        }
        else
            _gameCore = FindAnyObjectByType(typeof(GameCore)) as GameCore;
    }

    void Start()
    {
        _tables = new List<TableManager>();
        TableManager whitetable = new TableManager(ChipColor.White);
        _tables.Add(whitetable);
        _selectedtable = _tables[0];
        _banker = new BankManager();
        _banker.CreateTokens(100, ChipColor.White);
        _runManager = new RunManager(_banker, _gameCore);
        _ui.InitiateUI(_banker, _selectedtable);
        _selectedtable.CallBank += _banker.Called;
        _ui.PlayerHandClicked += OnHandClicked;
        _ui.ShopItemClicked += ShopItemClicked;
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
    public void Double()
    {
        _selectedtable.PlayerDouble();
    }
    public void Split()
    {
        _selectedtable.PlayerSplit();
    }

    public void Next()
    {
        _selectedtable.NewRound();
    }

    public void FirstBetButton()
    {
        int number = new int();
        number -= 50;
        _selectedtable.AddBetValue(number);
    }
    public void SecondBetButton()
    {
        _selectedtable.AddBetValue(1);
    }
    public void ThirdBetButton()
    {
        _selectedtable.AddBetValue(10);
    }

    public void BetAllButton()
    {
        _selectedtable.PlaceBetOnAll();
    }

    public void ResetBetButton()
    {
        _selectedtable.RemoveAllBets();
    }
    
    private void OnHandClicked(Hand playerHand)
    {
        _selectedtable.GetClick(playerHand);
    }

    private void ShopItemClicked(Upgrade upgrade)
    {
        _runManager.BuyShopUpgrade(_selectedtable.Table ,upgrade);
    }

    public void PullTableUpdates()
    {
        
    }
}

using System.Collections.Generic;
using UnityEngine;


public class RunManager
{
    private BankManager _bankManager;
    private GameCore _gameCore;
    
    public void BuyShopUpgrade(Table table, Upgrade upgrade)
    {
        _gameCore.ApplyUpgrade(table, upgrade);
    }

    public RunManager(BankManager bank,  GameCore gameCore)
    {
        _bankManager = bank;
        _gameCore = gameCore;
    }
}

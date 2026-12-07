using System.Collections.Generic;
using System.Dynamic;
using UnityEngine;


public class TableManager
{
    public event System.Action TableUpdate;
    public event BankManager.BankCallHandler CallBank;
    
    public ChipType TableColor;
    public Round GameInstance;
    public List<Hand> Players;
    public Hand Dealer;
    public List<Chip> Pot;
    public BlackjackRules rules;
    public Hand SelectedPlayer;

    public TableManager(ChipType color, BlackjackRules r) // HOMELESS SHIT, MAKE CODES LATER
    {
        rules = r;
        TableColor = color;
        Players = new List<Hand>();
        for (int i = 0; i < 3; i++)
        {
            Players.Add(new Hand());
        }
        Dealer = new Hand();
        GameInstance = new Round(rules, Players, Dealer);
        SelectedPlayer = Players[0];
        GameInstance.HandToCollect += CollectHand;
        GameInstance.PlayerUpdate += UpdatePlayer;
    }

    // Queue Section
    private float _wait;
    public void Tick(float _deltaTime)
    {
        if (_wait > 0) { _wait -= _deltaTime; return; }
        if (GameInstance.Steps.Count == 0) return;

        Round.Step s = GameInstance.Steps.Dequeue();
        s.Action();
        _wait = s.Delay;
        TableUpdate?.Invoke();
    }

    public bool NewRound()
    {
        if(GameInstance.Status != GameStates.AwaitingBet)
            return false;
        GameInstance.StartNewRound(Players, Dealer);
        TableUpdate?.Invoke();
        return true;
    }

    public bool PlayerHit()
    {
        GameInstance.Hit(SelectedPlayer);
        TableUpdate?.Invoke();
        return true;
    }

    public bool PlayerStand()
    {
        GameInstance.Stand(SelectedPlayer);
        TableUpdate?.Invoke();
        return true;
    }

    public void PlaceBet(Hand player)
    {
        List<Chip> c = CallBank?.Invoke(TableColor, request: 1);
        player.Pot.AddRange(c);
        TableUpdate?.Invoke();
    }

    public HandStatus GetPlayerState()
    {
        return GameInstance.Players[0].Status;
    }
    public List<int> GetPlayerScores()
    {
        int dscore = GameInstance.Dealer.GetScore();
        int pscore = GameInstance.Players[0].GetScore();
        List<int> output = new List<int>();
        output.Add(dscore);
        output.Add(pscore);
        return output;
    }

    public void UpdatePlayer()
    {
        if (SelectedPlayer != null || SelectedPlayer.Status != HandStatus.Active)
            return;
        SelectedPlayer = GameInstance.GetNextPlayer();
    }
    public void SelectPlayer(Hand player)
    {
        if(player == null)
            SelectedPlayer = player;
    }

    public void GetClick(int index)
    {
        if (GameInstance.Status == GameStates.AwaitingBet)
        {
            SelectedPlayer = Players[index];
            PlaceBet(SelectedPlayer);
            return;
        }
        else if (GameInstance.Status == GameStates.PlayersTurn && Players[index].Status == HandStatus.Active)
        {
            SelectedPlayer = Players[index];
        }
    }

    public void CollectHand(Hand player, bool isItBlackjack)
    {
        // First get multiplier from rulebook
        List<Chip> pot = player.Pot;
        float multiplier;
        if (player.Status == HandStatus.Win && isItBlackjack)
            multiplier = rules.BlackjackWinPayout;
        else if (player.Status == HandStatus.Win)
            multiplier = rules.NormalWinPayout;
        else if (player.Status == HandStatus.Lose)
            multiplier = rules.LossPayout;
        else if (player.Status == HandStatus.Draw)
            multiplier = rules.PushPayout;
        else
            multiplier = 0;
        
        // Then send it to ChipProcessor
        pot = ProcessChips(pot, multiplier);

        if (player.WinStreak < rules.WinStreakQuota)
            player.Pot = pot;
        else
        {
            player.Pot.Clear();
            if (pot == null)
                return;
            
            CallBank?.Invoke(TableColor, pot);
        }

    }

    public List<Chip> ProcessChips(List<Chip> chipsToProcess, float multiplier)
    {
        List<Chip> result = new List<Chip>();
        foreach (Chip chip in chipsToProcess)
        {
            int copies = Mathf.RoundToInt(multiplier);
            for (int i = 0; i < copies; i++)
                result.Add(new Chip(chip.Type));
        }
        return result;
    }

}

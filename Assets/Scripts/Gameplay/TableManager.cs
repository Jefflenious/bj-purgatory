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
    public int CurrentBet = 1;
    public int BetCap = 500;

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
    private bool _roundIsBusy;

    public void Tick(float _deltaTime)
    {
        if (_wait > 0)
        {
            _wait -= _deltaTime;
            return;
        }

        if (GameInstance.Steps.Count == 0)
        {
            _roundIsBusy = false;
            return;
        }
        
        _roundIsBusy = true;
        Round.Step s = GameInstance.Steps.Dequeue();
        s.Action();
        _wait = s.Delay;
        TableUpdate?.Invoke();
    }

    public bool NewRound()
    {
        if (_roundIsBusy)
            return false;
        if(GameInstance.Status != GameStates.AwaitingBet)
            return false;
        SelectedPlayer = null;
        GameInstance.StartNewRound(Players, Dealer);
        TableUpdate?.Invoke();
        return true;
    }

    public bool PlayerHit()
    {
        if (_roundIsBusy)
            return false;
        GameInstance.Hit(SelectedPlayer);
        TableUpdate?.Invoke();
        return true;
    }

    public bool PlayerStand()
    {
        if (_roundIsBusy)
            return false;
        GameInstance.Stand(SelectedPlayer);
        TableUpdate?.Invoke();
        return true;
    }

    public bool PlayerDouble()
    {
        if (_roundIsBusy)
            return false;
        int pot = SelectedPlayer.Pot.Count;
        List<Chip> bet = new List<Chip>();
        bet = CallBank?.Invoke(TableColor, request: pot);
        if (bet == null)
            return false;
        GameInstance.Double(SelectedPlayer, bet);
        return true;
    }

    public bool PlayerSplit()
    {
        return true;
    }

    public void PlaceBet(Hand player)
    {
        List<Chip> c = CallBank?.Invoke(TableColor, request: CurrentBet);
        if (c != null)
            player.Pot.AddRange(c);
        TableUpdate?.Invoke();
    }

    public void RemoveBet(Hand player)
    {
        if (player.Pot == null)
            return;
        List<Chip> c = new List<Chip>();
        c.AddRange(player.Pot);
        player.Pot.Clear();
        CallBank?.Invoke(TableColor, c);
    }

    public void PlaceBetOnAll()
    {
        foreach (var player in Players)
        {
            PlaceBet(player);
        }
        TableUpdate?.Invoke();
    }

    public void RemoveAllBets()
    {
        foreach (var player in Players)
        {
            RemoveBet(player);
        }
        TableUpdate?.Invoke();
    }

    public void AddBetValue(int amount)
    {
        int bet = CurrentBet;
        bet += amount;
        if (bet < 1)
            CurrentBet = 1;
        else if (bet > BetCap)
            CurrentBet = BetCap;
        else if (CurrentBet == 1 && amount != 1)
            CurrentBet = amount;
        else
            CurrentBet = bet;
        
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
        if (SelectedPlayer == null)
            SelectPlayer(GameInstance.GetNextPlayer());
        else if (SelectedPlayer.Status != HandStatus.Active)
            SelectPlayer(GameInstance.GetNextPlayer());
        else
            return;
        TableUpdate?.Invoke();
    }
    public void SelectPlayer(Hand player)
    {
        if(player != null && player.Status == HandStatus.Active)
            SelectedPlayer = player;
        TableUpdate?.Invoke();
    }

    public void GetClick(int index)
    {
        if (GameInstance.Status == GameStates.AwaitingBet)
        {
            PlaceBet(Players[index]);
        }
        else if (GameInstance.Status == GameStates.PlayersTurn && Players[index].Status == HandStatus.Active)
        {
            SelectPlayer(Players[index]);
        }
        TableUpdate?.Invoke();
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

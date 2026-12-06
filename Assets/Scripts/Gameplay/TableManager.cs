using System.Collections.Generic;



public class TableManager
{
    public event System.Action TableUpdate;
    
    public ChipType TableColor;
    public Round GameInstance;
    public List<Hand> Players;
    public Hand Dealer;
    public List<Chip> Pot;
    public BlackjackRules rules;
    public Hand SelectedPlayer;

    public TableManager(ChipType color) // HOMELESS SHIT, MAKE CODES LATER
    {
        rules = new BlackjackRules();
        TableColor = color;
        Players = new List<Hand>();
        Players.Add(new Hand());
        Dealer = new Hand();
        GameInstance = new Round(rules, Players, Dealer);
        SelectedPlayer = Players[0];
    }

    public void Tick(float _deltaTime)
    {
        
    }

    public bool NewRound(List<Chip> chips)
    {
        if(GameInstance.Status != GameStates.AwaitingBet)
            return false;
        SelectedPlayer.Pot = chips; // TEMPORARY CHIP TESTER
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
    

    public void ForcePlayerSwap()
    {
        
    }

}

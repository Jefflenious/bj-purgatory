using System.Collections.Generic;
using UnityEngine;

public enum GameStates
{AwaitingBet, Initializng, PlayersTurn, DealersTurn, Results}
public class Round
{
    private Deck _shoe;
    private Deck  _discards;
    public List<Hand> Players { get; private set; }
    public Hand Dealer { get; private set; }
    public GameStates Status { get; private set; }
    private BlackjackRules _rules;

    public Round(BlackjackRules r, List<Hand> players, Hand dealer)
    {
        _rules = r;
        Players = players;
        Dealer = dealer;
        _shoe = new Deck();
        Status = GameStates.AwaitingBet;
    }
    public void StartNewRound(List<Hand> playerList, Hand dealer)
    {
        Players = playerList;
        Dealer = dealer;
        Status = GameStates.Initializng;
        InitializeNewRound();
    }
    public void UpdateRules(BlackjackRules r) {_rules = r;}
    public bool Hit(Hand p)
    {
        if(Status != GameStates.PlayersTurn)
            return false;
        for(int i = 0; i < _rules.PlayerDrawPerHit; i++)
            {        
            Card c = _shoe.DealCard();
            if (c == null)
                continue; 
            p.AddCard(c);
            }
        RoundTick();
        return true;   
    }

    public bool Stand(Hand p)
    {
        if(Status != GameStates.PlayersTurn)
            return false;
        p.Status = HandStatus.Stand;
        RoundTick();
        return true;
    }
    private void UpdateShoe()
    {
        if (_shoe == null)
            _shoe = new Deck();
        if (_shoe.DeckExpired)
        {
            _shoe.CreateNewDeck(_rules.DeckAmount);
            if (_rules.DeckShuffle)
                _shoe.Shuffle();
            _discards = new Deck();
        }
    }

    private void DrawNewHand(Hand p, bool isDealer = false)
    {
        if(isDealer)
            for(int i = 0; i < _rules.DealerStartingCards; i++)
                {p.AddCard(_shoe.DealCard(_rules.DealerStartingHiddenCards > i));}
        else
            for(int i = 0; i < _rules.PlayerStartingCards; i++)
                {p.AddCard(_shoe.DealCard(_rules.PlayerStartingHiddenCards > i));}         
    }
    private void InitializeNewRound()
    {
        UpdateShoe();   // fill the shoe before anyone draws
        foreach (Hand p in Players)
        {
            p.Clear();
            p.Status = HandStatus.Active;
            DrawNewHand(p);
        }
        Dealer.Clear();
        Dealer.Status = HandStatus.Active;
        DrawNewHand(Dealer, true);
        if (!PreTurnCheck()) PlayerTurn(); else DealerTurn();
    }
    private void RoundTick()
    {
        foreach(Hand p in Players)
        {
            if(p.Status == HandStatus.Active && p.GetScore() > _rules.BustNumber)
                {p.Lose();}
            else if(p.Status == HandStatus.Active && p.GetScore() == _rules.BustNumber)
                {p.Stand();}
        }

        for(int i = 0; i < Players.Count; i++)
            if(Players[i].Status == HandStatus.Active) return;
        else
            DealerTurn();        
    }
    private bool PreTurnCheck()
    {
        if(_rules.DealerBlackjackNoContest && _rules.DealerBlackjackInstaShow && _rules.BustNumber == Dealer.GetScore(true))
            foreach(Hand p in Players)
                {p.Lose(); return true;}
        if(_rules.DealerBlackjackInstaShow && _rules.BustNumber == Dealer.GetScore(true))
            foreach(Hand p in Players)
                {p.Stand(); return true;}
        if(_rules.PlayerBlackjackTriggerWin && !_rules.PlayerBlackjackNoContest)
        {
            foreach(Hand p in Players)
            {if(p.GetScore(true) == _rules.BustNumber && p.Cards.Count == 2) p.Win();}
            return false;
        }
        return false;
    }
    private void PlayerTurn()
    {
        foreach (Hand p in Players)
            if (p.Status == HandStatus.Active)
            {
                Status = GameStates.PlayersTurn;
                return;
            }
        JudgeFinalResults();
    }
    private void DealerTurn()
    {
        Status = GameStates.DealersTurn;
        foreach(Hand p in Players)
            p.RevealHand();
        Dealer.RevealHand();
        while (Dealer.GetScore() < _rules.DealerStandsOn)
            {Card card = _shoe.DealCard();
            if (card == null) break;
            Dealer.AddCard(card);}
        if(Dealer.GetScore(true) > _rules.BustNumber)
            Dealer.Lose();
        JudgeFinalResults();
    }
    private void JudgeFinalResults()
    {
        int dscore = Dealer.GetScore(true);
        foreach(Hand p in Players)
        {
            if(p.Status != HandStatus.Stand) continue;
            int pscore = p.GetScore(true);
            if(Dealer.Status == HandStatus.Lose)
                p.Win();
            else if(dscore < pscore)
                p.Win();
            else if(dscore == pscore)
                p.Draw();
            else if(dscore > pscore)
                p.Lose();
            else
                p.Lose();
        }

        Status = GameStates.AwaitingBet;
    }

    // Chip Process
    public List<Chip> CollectPot()
    {
        return ProcessPot(); // WHY THE FUCK DOES THIS EVEN EXIST? CAUSE FUCK YOU THAT'S WHY
    }
    private List<Chip> ProcessPot()
    {
        List<Hand> toCollect = new List<Hand>();
        toCollect = CheckCollectables();
        List<Chip> collected = new List<Chip>();

        float winMultiplier = _rules.NormalWinPayout;
        float drawMultiplier = _rules.PushPayout;
        float loseMultiplier = _rules.LossPayout;
        float bjMultiplier = _rules.BlackjackWinPayout;

        foreach(Hand player in toCollect)
        {
            if(player.Status == HandStatus.Win)
            {
                if(player.Cards.Count == 2)
                {
                    collected.AddRange(PotMultiplier(player.Pot, bjMultiplier));
                    player.Pot.Clear();
                }
                else
                {
                    collected.AddRange(PotMultiplier(player.Pot, winMultiplier));
                    player.Pot.Clear();
                }
            }
            if(player.Status == HandStatus.Draw)
            {
                collected.AddRange(PotMultiplier(player.Pot, drawMultiplier));
                player.Pot.Clear();
            }
            if(player.Status == HandStatus.Lose)
            {
                collected.AddRange(PotMultiplier(player.Pot, loseMultiplier));
                player.Pot.Clear();
            }
        }

        return collected;
    }
    private List<Hand> CheckCollectables()
    {
        List<Hand> collectables = new List<Hand>();
        foreach(Hand player in Players)
        {
            if(player.Status == HandStatus.Lose 
            || player.Status == HandStatus.Win 
            || player.Status == HandStatus.Draw)
            {
                collectables.Add(player);
            }
        }
        return collectables;
    }
    private List<Chip> PotMultiplier(List<Chip> chips, float multiplier)
    {
        List<Chip> result = new List<Chip>();
        foreach (Chip chip in chips)
        {
            int copies = Mathf.RoundToInt(multiplier);
            for (int i = 0; i < copies; i++)
                result.Add(new Chip(chip.Type));
        }
        return result;
    }

}

using System.Collections.Generic;
using UnityEngine;

public enum GameStates
{AwaitingBet, Initializng, PlayersTurn, DealersTurn, Results}
public class Round
{
    private Deck Shoe;
    public List<Hand> Players { get; private set; }
    public Hand Dealer { get; private set; }
    public GameStates RoundState { get; private set; }
    public BlackjackRules rules;

    public Round(BlackjackRules r)
    {
        rules = r;
        Shoe = new Deck();
        Players = new List<Hand>();
        Dealer = new Hand();
        RoundState = GameStates.AwaitingBet;
    }
    public void StartNewRound(List<Hand> pList)
    {
        Players = pList;
        RoundState = GameStates.Initializng;
        Shoe = new Deck();
        Shoe.Shuffle();
        InitializeNewRound();
    }
    public void UpdateRules(BlackjackRules r) {rules = r;}
    public bool Hit(Hand p)
    {
        if(RoundState != GameStates.PlayersTurn)
            return false;
        for(int i = 0; i < rules.PlayerDrawPerHit; i++)
            {        
            Card c = Shoe.DealCard();
            if (c == null)
                continue; 
            p.AddCard(c);
            }
        RoundTick();
        return true;   
    }

    public bool Stand(Hand p)
    {
        if(RoundState != GameStates.PlayersTurn)
            return false;
        p.Status = HandStatus.Stand;
        RoundTick();
        return true;
    }

    private void DrawNewHand(Hand p, bool isDealer = false)
    {
        if(isDealer)
            for(int i = 0; i < rules.DealerStartingCards; i++)
                {p.AddCard(Shoe.DealCard(rules.DealerStartingHiddenCards > i));}
        else
            for(int i = 0; i < rules.PlayerStartingCards; i++)
                {p.AddCard(Shoe.DealCard(rules.PlayerStartingHiddenCards > i));}         
    }
    private void InitializeNewRound()
        {foreach(Hand p in Players)
            {p.Clear(); p.Status = HandStatus.Active; DrawNewHand(p);}
        Dealer.Clear();
        Dealer.Status = HandStatus.Active;
        DrawNewHand(Dealer, true);
        if(!PreTurnCheck()) {PlayerTurn();} else {DealerTurn();}}
    private void RoundTick()
    {
        foreach(Hand p in Players)
        {
            if(p.Status == HandStatus.Active && p.GetScore() > rules.BustNumber)
                {p.Lose();}
            else if(p.Status == HandStatus.Active && p.GetScore() == rules.BustNumber)
                {p.Stand();}
        }

        for(int i = 0; i < Players.Count; i++)
            if(Players[i].Status == HandStatus.Active) return;
        else
            DealerTurn();        
    }
    private bool PreTurnCheck()
    {
        if(rules.DealerBlackjackNoContest && rules.DealerBlackjackInstaShow && rules.BustNumber == Dealer.GetScore(true))
            foreach(Hand p in Players)
                {p.Lose(); return true;}
        if(rules.DealerBlackjackInstaShow && rules.BustNumber == Dealer.GetScore(true))
            foreach(Hand p in Players)
                {p.Stand(); return true;}
        if(rules.PlayerBlackjackTriggerWin && !rules.PlayerBlackjackNoContest)
        {
            foreach(Hand p in Players)
            {if(p.GetScore(true) == rules.BustNumber && p.Cards.Count == 2) p.Win();}
            return false;
        }
        return false;
    }
    private void PlayerTurn()
    {
        foreach (Hand p in Players)
            if (p.Status == HandStatus.Active)
            {
                RoundState = GameStates.PlayersTurn;
                return;
            }
        JudgeFinalResults();
    }
    private void DealerTurn()
    {
        RoundState = GameStates.DealersTurn;
        foreach(Hand p in Players)
            p.RevealHand();
        Dealer.RevealHand();
        while (Dealer.GetScore() < rules.DealerStandsOn)
            {Card card = Shoe.DealCard();
            if (card == null) break;
            Dealer.AddCard(card);}
        if(Dealer.GetScore(true) > rules.BustNumber)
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

        RoundState = GameStates.AwaitingBet;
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

        float winMultiplier = rules.NormalWinPayout;
        float drawMultiplier = rules.PushPayout;
        float loseMultiplier = rules.LossPayout;
        float bjMultiplier = rules.BlackjackWinPayout;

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

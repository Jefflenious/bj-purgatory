using System.Collections.Generic;
using System.Dynamic;
using JetBrains.Annotations;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum GameStates
{AwaitingBet, Initializng, PlayersTurn, DealersTurn, Results}
public class Round
{
#region Variables

    public List<Hand> Players;
    public Hand Dealer;
    public GameStates Status;
    public event System.Action<Hand, bool> HandToCollect;
    public event System.Action PlayerUpdate;
    public event System.Action<string> ErrorOutput;
#endregion

#region Private References
    private Deck _shoe;
    private Deck _discards;
    private Rules _rules;
#endregion

#region Action Queue System
    public struct Step
    {
        public System.Action Action;
        public float Delay;
    }
    
    public readonly Queue<Step> Steps = new Queue<Step>();

    private void Enqueue(System.Action action, float delay)
    {
        Steps.Enqueue(new Step() { Action = action, Delay = delay });
    }
#endregion

#region Construction
    public Round(List<Hand> players, Hand dealer, [CanBeNull] Rules rules)
    {
        _rules = rules != null?  rules : GameCore.DefaultRules();
        Players = players;
        Dealer = dealer;
        _shoe = new Deck();
        _discards = new Deck();
        Status = GameStates.AwaitingBet;
    }
#endregion

#region Table Input Functions
    public void Hit(Hand player)
    {
        if (Status != GameStates.PlayersTurn)
        {
            ErrorRound(1);
            return;
        }
        else
        {
            InitiateDrawCard(player);
            Enqueue(RoundTick, _rules.ActionDelay);
        }
    }
    public void Stand(Hand player)
    {
        if (Status != GameStates.PlayersTurn)
        {
            ErrorRound(1);
            return;
        }
        else
        {
            HandStand(player);
            Enqueue(RoundTick, _rules.ActionDelay);
        }
    }
    public void Double(Hand player, List<Chip> chips)
    {
        if (Status != GameStates.PlayersTurn)
        {
            ErrorRound(1);
        }
        else if (player.FirstMove)
        {
            ErrorRound(3);
        }
        else
        {
            player.Pot.AddRange(chips);
            player.FirstMove = true;
            InitiateDrawCard(player);
            HandStand(player);
            Enqueue(RoundTick, _rules.ActionDelay);
        }
    }
    public void Split()
    {
        
    }
    public void PlaceBet()
    {
        
    }
    public void SkipResults()
    {
        if (Status != GameStates.Results)
            return;
        
        Status = GameStates.AwaitingBet;
    }
    public void PushNewRules(Rules rules)
    {
        _rules = rules;
    }
    public void StartNewRound(List<Hand> playerList, Hand dealer)
    {
        Players = playerList;
        Dealer = dealer;
        InitializeNewRound();
    }
    public Hand GetNextPlayer()
    {
        foreach (var hand in Players)
        {
            if (CheckActive(hand))
                return hand;
        }
        return null;
    }
    public void GetUITick()
    {
        
    }

#endregion

#region State Change Functions
    private void AwaitingBet()
    {
        Status = GameStates.AwaitingBet;
        
    }
    private void Initializing()
    {
        Status = GameStates.Initializng;   
    }
    private void PlayersTurn()
    {
        Status = GameStates.PlayersTurn;
        PlayerUpdate?.Invoke();
    }
    private void DealerTurn(int whenStand, int cardPerHit, int challengerScore, bool doStand, bool doStandOnWin, bool standsOnSoft)
    {
        // Just in case there are no cards
        if (_shoe.Cards.Count == 0)
        {
            InitiateFinalJudgements();
            return;
        }
        int dealerScore = Dealer.GetScore();
        bool isSoft = Dealer.State == HardState.Soft;
        bool mustHit = dealerScore < whenStand ||
                       (dealerScore == whenStand
                        && isSoft
                        && !standsOnSoft);
        if (dealerScore > _rules.BustNumber)
            InitiateFinalJudgements();
        else if (doStandOnWin && dealerScore > challengerScore)
            InitiateFinalJudgements();
        else if (doStand && !mustHit)
            InitiateFinalJudgements();
        else
        {
            for (int i = 0; i < cardPerHit; i++)
            {
                Enqueue(() => DrawCard(Dealer, false), 
                    _rules.DrawDelay);
            }

        Enqueue(() => DealerTurn(whenStand, 
                cardPerHit, challengerScore, 
                doStand, doStandOnWin, standsOnSoft), 
                _rules.ActionDelay);
        }
    }
    private void Results()
    {
        
    }
#endregion

#region Hand Interaction Functions
    private void HandInactive(Hand player)
    {
        player.Status = HandStatus.Inactive;
    }
    private void HandStand(Hand player)
    {
        player.Status = HandStatus.Stand;
    }
    private void HandActive(Hand player)
    {
        player.Status = HandStatus.Active;
    }
    private void HandLose(Hand player)
    {
        player.Status = HandStatus.Lose;
        HandToCollect?.Invoke(player, false);
    }
    private void HandDraw(Hand player)
    {
        player.Status = HandStatus.Draw;
        HandToCollect?.Invoke(player, false);
    }

    private void HandWin(Hand player, bool bj = false)
    {
        player.Status = HandStatus.Win;
        HandToCollect?.Invoke(player, bj);
    }

    private void RevealAllHands()
    {
        foreach (var hand in Players)
        {
            foreach (Card card in hand.Cards)
            {
                if(card.Hidden)
                    Enqueue(() => RevealCardInHand(hand, card), _rules.ActionDelay);
            }
        }
        foreach (Card card in Dealer.Cards)
        {
            if(card.Hidden)
                Enqueue(() => RevealCardInHand(Dealer, card), _rules.ActionDelay);
        }
    }
    private void RevealCardInHand(Hand player, Card card)
    {
        player.RevealCard(card);
    }
    private void RemoveCardFromHand()
    {
        
    }
    private void SendCardToHand(Card card, Hand player, Hand source = null)
    {
        if (source == null)
        {
            player.AddCard(card);
        }
    }
    private bool CheckBust(Hand player)
    {
        // Status can only change during player's turn
        if (player.Status == HandStatus.Lose && Status != GameStates.PlayersTurn)
            return true;
        
        int bustNubmer = _rules.BustNumber;
        int playerScore = player.GetScore();
        return bustNubmer <  playerScore;
    }
    private bool CheckBlackjack(Hand player)
    {
        // Rule: Don't hold more cards than starting cards, match the current bust number
        bool isDealer = Dealer == player;
        int startingHandCount = isDealer ? _rules.DealerStartingCards : _rules.PlayerStartingCards;
        int bustNumber = _rules.BustNumber;
        if (player.Cards.Count <= startingHandCount && player.GetScore(true) == bustNumber)
            return true;

        return false;
    }
    private bool CheckWin(Hand player)
    {
        // You can only ask for a draw check when it's dealer's turn
        if (Status != GameStates.DealersTurn)
            return false;
        if (player.Status == HandStatus.Win)
            return true;
        
        if (player.GetScore(true) > Dealer.GetScore(true))
            return true;
        
        return false;
    }
    private bool CheckDraw(Hand player)
    {
        // You can only ask for a draw check when it's dealer's turn
        if (Status != GameStates.DealersTurn)
            return false;
        if (player.Status == HandStatus.Draw)
            return true;

        if (player.GetScore(true) == Dealer.GetScore(true))
            return true;
        return false;
    }
    private bool CheckActive(Hand player)
    {
        // You can't checkactive when it's not player's turn
        if (Status != GameStates.PlayersTurn)
            return false;
        if (player.Status == HandStatus.Active)
            return true;
        return false;
    }
    private bool CheckStand(Hand player)
    {
        if (player.Status == HandStatus.Stand)
            return true;
        // This only works during Player's turn
        if (Status != GameStates.PlayersTurn)
            return false;
        if (!CheckBust(player) && player.GetScore() == _rules.BustNumber)
            return true;
        return false;
    }
#endregion

#region Deck Interaction Functions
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
    private void DrawCard(Hand hand, bool isCardHidden)
    {
        Card card = _shoe.DealCard(isCardHidden);
        if (card == null)
        {
            ErrorRound(2);
            InitiateFinalJudgements();
            return;
        }
        SendCardToHand(card, hand);
    }
    private void DiscardCard(Card card)
    {
        if (_discards == null)
            _discards = new Deck();
        _discards.RecieveCard(card);
    }
#endregion

#region Game Logic Process Functions
    private void InitiateDrawCard(Hand hand, bool isStartingHand = false)
    {
        bool isDealer = (Dealer == hand);
        int drawAmount;
        int hiddenCount = 0;
        // Decide how many to draw based on rules
        if (isStartingHand)
        { 
            HandActive(hand);
            hand.IsSplit = false;
            hand.FirstMove = false;
            drawAmount  = isDealer ? _rules.DealerStartingCards : _rules.PlayerStartingCards;
            hiddenCount = isDealer ? _rules.DealerStartingHiddenCards : _rules.PlayerStartingHiddenCards;
        }
        else
        { 
            drawAmount = isDealer ? _rules.DealerDrawPerHit : _rules.PlayerDrawPerHit;
        }
        for (int i = 0; i < drawAmount; i++)
        {
            bool hide = i >= drawAmount - hiddenCount;
            Enqueue(() => DrawCard(hand, hide), _rules.DrawDelay);
        }
    }
    private void InitializeNewRound()
    {
        Status = GameStates.Initializng;
        UpdateShoe();
        Dealer.Clear();
        Dealer.Status = HandStatus.Active;
        foreach (Hand player in Players)
        {
            player.Clear();
            InitiateStartingHand(player);
        }
        InitiateStartingHand(Dealer);
        Enqueue(FinishDeal, _rules.ActionDelay);
    }

    private void FinishDeal()
    {
        if (CheckEarlyWin())
        {
            InitiateDealerTurn();
            return;
        }
        InitiatePlayersTurn();
    }
    private void InitiateStartingHand(Hand player, bool isDealer = false)
    {
        /*      ATTENTION
         *      This function is reserved
         *      Normally in blackjack players take turns when it comes to
         *      drawing cards, so this is reserved for that function
         */
        InitiateDrawCard(player, true);
    }
    private bool CheckEarlyWin()
    {
        // Return = true means Dealer should get a turn
        // Return = false means continue as usual
        bool dealerBjShow = _rules.DealerBlackjackInstaShow;
        bool playerBJInstaWin = _rules.PlayerBlackjackTriggerWin;
        bool dealerBJOverrides =  _rules.DealerBlackjackNoContest;
        bool playerBJForAll = _rules.PlayerBlackjackForAll;
        
        // No early win if neither of the first 2 options are activated
        if (!dealerBjShow && !playerBJInstaWin)
            return false;
        bool dealerHasABJ = CheckBlackjack(Dealer);
        
        // Override rule check, all players lose no matter what if this is true
        if (dealerBJOverrides && dealerHasABJ && dealerBjShow)
        {
            foreach (var player in Players)
            {
                HandLose(player);
                // ADD ENQUEUE HERE LATER
            }
            HandWin(Dealer);
            return true;
        }
        
        // Niche rule, one player BJ can save everyone if this rule is at play
        if (playerBJForAll && dealerHasABJ && dealerBjShow)
        {
            bool saved = false;
            foreach (var player in Players)
            {
                if (CheckBlackjack(player))
                    saved = true;
            }

            if (saved)
            {
                foreach (var player in Players)
                {
                    HandStand(player);
                }
                return true;
                // ENQUEUE MARKER
            }

            foreach (var player in Players)
            {
                HandLose(player);
            }
            HandWin(Dealer);
            return true;
            // ENQUEUE MARKER
        }
        
        // Lastly, if dealer early shows his blackjack do this
        if (dealerBjShow && dealerHasABJ)
        {
            foreach (var player in Players)
            {
                HandStand(player);
            }
            return true;
            //ENQUEUE MARKER
        }
        
        // Before we proceed, let's make sure the players can actually early win
        if (!playerBJInstaWin)
            return false;
        
        // Now here's the player BJ only section
        List<Hand> bjHands = new List<Hand>();
        foreach (var player in Players)
            if (CheckBlackjack(player)) bjHands.Add(player);
        
        // If there are no blackjacks then just stop
        if (bjHands.Count == 0)
            return false;
        
        // If the oneforall rule is on then everybody wins
        if (playerBJForAll)
        {
            foreach (var player in Players)
            {
                HandWin(player, true);
            }
            return true;
        }
        
        // Otherwise every blackjack wins and the game continues
        foreach (var player in bjHands)
        {
            HandWin(player, true);
        }

        return false;
    }
    private bool CheckAnyActivePlayer(bool isDealerAsking = false)
    {
        foreach (var player in Players)
        {
            if (CheckActive(player) && !isDealerAsking)
                return true;
            if (CheckStand(player) && isDealerAsking)
                return true;
        }
        return false;
    }

    private void InitiatePlayersTurn()
    {
        PlayersTurn();
        if (!CheckAnyActivePlayer())
            InitiateDealerTurn();
    }
    private void InitiateDealerTurn()
    {
        Status = GameStates.DealersTurn;
        // We reveal all hands no matter what at this point
        RevealAllHands();
        
        // And then dealer doesn't have to take a turn if he has no opponents
        if (!CheckAnyActivePlayer(true))
        {
            Enqueue(InitiateFinalJudgements, _rules.ActionDelay);
            return;
        }
        
        // If we're past everything, the dealer fights for it's life
        int whenStand = _rules.DealerStandsOn;
        int cardPerHit = _rules.DealerDrawPerHit;
        bool doStand = !_rules.DealerIgnoresStandLimit;
        bool doStandOnWin = _rules.DealerStandsOnWin;
        bool standsOnSoft = _rules.DealerStandsOnSoft;
        int challengerScore = 0;
        foreach (var player in Players)
        {
            if (challengerScore < player.GetScore() 
                && player.Status == HandStatus.Stand)
                challengerScore = player.GetScore();
        }
        
        Enqueue(() => DealerTurn(whenStand, cardPerHit, 
            challengerScore, doStand, doStandOnWin, 
            standsOnSoft), _rules.ActionDelay);
    }
    private void InitiateFinalJudgements()
    {
        if(Status != GameStates.DealersTurn)
            RevealAllHands();
        int dealerScore = Dealer.GetScore(true);
        bool dealerBust = dealerScore > _rules.BustNumber;
        Status = GameStates.Results;
        
        foreach (var player in Players)
        {
            if (player.Status != HandStatus.Stand) continue;
            int score = player.GetScore(true);
            
            if (dealerBust ||  score > dealerScore) HandWin(player);
            else if (score == dealerScore) HandDraw(player);
            else HandLose(player);
        }
        
        Enqueue(() => { }, 2f);
        Enqueue(AwaitingBet, _rules.ActionDelay);
        
        // THIS NEEDS TO BE SEND TO Results() QUEUED ONE AT A TIME LATER
    }
    private void RoundTick()
    {
        foreach (var player in Players)
        {
            if (!CheckActive(player) || CheckStand(player))
                continue;
            if (CheckBust(player))
            {
                HandLose(player);
            }

            else if (CheckStand(player))
            {
                HandStand(player);
            }
        }
        
        PlayerUpdate?.Invoke();
        
        if (CheckAnyActivePlayer()) return;
        InitiateDealerTurn();
    }
    private void SendConcludedHandToTable()
    {
        
    }
    private void ErrorRound(int errorCode)
    {
        if (errorCode == 1)
            Debug.Log("It's not player's turn!");
        if (errorCode == 2)
            Debug.Log("No more cards to draw!");
        if (errorCode == 3)
            Debug.Log("You can only do that on your first move!");
        if (errorCode == 4)
            Debug.Log("Not enough Balance!");
    }
    private void CauseUITick()
    {
        
    }
    private void CauseUICardDrawTick()
    {
        
    }
#endregion

}

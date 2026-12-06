using UnityEngine;
using TMPro;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text chipText;
    [SerializeField] private TMP_Text dealerScore;
    [SerializeField] private TMP_Text playerScore; 
    [SerializeField] private TMP_Text statusText;
    private BankManager _bankManager;
    private TableManager _tableManager;
    
    public void AssignBank(BankManager bankManager)
    {
        if (_bankManager != null) _bankManager.BalanceChanged -= UIChipUpdate;
        _bankManager = bankManager;
        _bankManager.BalanceChanged += UIChipUpdate;
        UIChipUpdate();
    }

    public void AssignTable(TableManager tableManager)
    {
        if (_tableManager != null) _tableManager.TableUpdate -= UIScoreUpdate;
        _tableManager = tableManager;
        _tableManager.TableUpdate += UIScoreUpdate;
        UIScoreUpdate();
    }

    public void UIChipUpdate()
    {
        chipText.text = "Chips: " + _bankManager.GetBalance(ChipType.White);
    }

    public void UIScoreUpdate()
    {
        playerScore.text = "Playera: " + _tableManager.SelectedPlayer.GetScore();
        dealerScore.text = "Dealer: " + _tableManager.Dealer.GetScore();
        
        if(_tableManager.SelectedPlayer.Status == HandStatus.Win)
            statusText.text = "Player Wins!";
        else if(_tableManager.SelectedPlayer.Status == HandStatus.Lose)
            statusText.text = "Player Loses!";
        else if(_tableManager.SelectedPlayer.Status == HandStatus.Draw)
            statusText.text = "Player Draws!";
        else
            statusText.text = "Awaiting Input";
        
    }

}

using UnityEngine;
using TMPro;

public class MainHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chipText;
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
        if (_tableManager.GameInstance.Status == GameStates.AwaitingBet)
            statusText.text = "Awaiting Bet!";
        else if (_tableManager.GameInstance.Status == GameStates.PlayersTurn)
            statusText.text = "Your turn";
        else if (_tableManager.GameInstance.Status == GameStates.DealersTurn)
            statusText.text = "";
        else if (_tableManager.GameInstance.Status == GameStates.Results)
            statusText.text = "Results!";
        else if (_tableManager.GameInstance.Status == GameStates.Initializng)
            statusText.text = "";


}

}

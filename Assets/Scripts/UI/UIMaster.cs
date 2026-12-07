using UnityEngine;

public class UIMaster : MonoBehaviour
{
    [SerializeField] private MainHUD mainHUD;
    [SerializeField] private TableUI tableUI;
    [SerializeField] private PanelsUI panelsUI;
    public event System.Action<int> PlayerSeatClicked;
    public void InitiateUI(BankManager bankManager, TableManager tableManager)
    {
        mainHUD.AssignBank(bankManager);
        mainHUD.AssignTable(tableManager);
        tableUI.Bind(tableManager);
        tableUI.SeatClicked += index => PlayerSeatClicked?.Invoke(index);
        panelsUI.Bind(tableManager);
    }
    
}

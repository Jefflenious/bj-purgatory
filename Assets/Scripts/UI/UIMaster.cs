using UnityEngine;

public class UIMaster : MonoBehaviour
{
    [SerializeField] private MainHUD mainHUD;
    [SerializeField] private TableUI tableUI;
    [SerializeField] private PanelsUI panelsUI;
    public event System.Action<Hand> PlayerHandClicked;
    public event System.Action<Upgrade> ShopItemClicked;
    public void InitiateUI(BankManager bankManager, TableManager tableManager)
    {
        mainHUD.AssignBank(bankManager);
        mainHUD.AssignTable(tableManager);
        tableUI.BindToTable(tableManager);
        tableUI.HandClicked += hand => PlayerHandClicked?.Invoke(hand);
        panelsUI.ShopClicked += Upgrade => ShopItemClicked?.Invoke(Upgrade); 
        panelsUI.Bind(tableManager);
    }
    
}

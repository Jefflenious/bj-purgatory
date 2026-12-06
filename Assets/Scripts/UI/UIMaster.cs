using UnityEngine;

public class UIMaster : MonoBehaviour
{
    [SerializeField] private MainHUD mainHUD;
    [SerializeField] private TableUI tableUI;
    [SerializeField] private PanelsUI panelsUI;

    public void InitiateUI(BankManager bankManager, TableManager tableManager)
    {
        mainHUD.AssignBank(bankManager);
        mainHUD.AssignTable(tableManager);
    }
    
}

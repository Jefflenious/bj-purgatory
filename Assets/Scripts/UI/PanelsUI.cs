using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanelsUI : MonoBehaviour
{
    [SerializeField] private GameObject playerPanel;
    [SerializeField] private GameObject betPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private string betAmountName = "BetAmount";

    private TMP_Text betAmountText;

    private TableManager _table;
    public void Bind(TableManager table)
    {
        if (_table != null) _table.TableUpdate -= Refresh;
        _table = table;
        _table.TableUpdate += Refresh;
        betAmountText = betPanel.transform.Find(betAmountName).GetComponent<TMP_Text>();
        Refresh();
    }

    public void Refresh()
    {
        if(_table.GameInstance.Status == GameStates.AwaitingBet)
            ShowPanel(betPanel);
        else
            HidePanel(betPanel);
        
        if(_table.GameInstance.Status == GameStates.PlayersTurn)
            ShowPanel(playerPanel);
        else
            HidePanel(playerPanel);
        
        betAmountText.text = _table.CurrentBet + "/" + _table.BetCap;
    }

    public void OpenShopPanel()
    {
        if(!shopPanel.activeInHierarchy)
            ShowPanel(shopPanel);
        else
            HidePanel(shopPanel);
    }

    public void ShowPanel(GameObject panel)
    {
        panel.SetActive(true);
    }

    public void HidePanel(GameObject panel)
    {
        panel.SetActive(false);
    }
}

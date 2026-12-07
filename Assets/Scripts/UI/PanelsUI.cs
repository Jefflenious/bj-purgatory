using UnityEngine;
using UnityEngine.UI;
public class PanelsUI : MonoBehaviour
{
    [SerializeField] private GameObject playerPanel;
    [SerializeField] private GameObject betPanel;
    private TableManager _table;
    public void Bind(TableManager table)
    {
        if (_table != null) _table.TableUpdate -= Refresh;
        _table = table;
        _table.TableUpdate += Refresh;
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

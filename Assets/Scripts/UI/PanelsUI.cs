using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanelsUI : MonoBehaviour
{
    [SerializeField] private GameObject playerPanel;
    [SerializeField] private GameObject betPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private string betAmountName = "BetAmount";
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private GameObject scrollerShop;
    [SerializeField] private List<GameObject> shopItems;

    private TMP_Text betAmountText;
    public event System.Action<Upgrade> ShopClicked;
    private TableManager _table;
    public void Bind(TableManager table)
    {
        if (_table != null) _table.TableUpdate -= Refresh;
        _table = table;
        _table.TableUpdate += Refresh;
        betAmountText = betPanel.transform.Find(betAmountName).GetComponent<TMP_Text>();
        InitializeShopItems();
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

    public void InitializeShopItems()
    {
        FlushShopItems();
        Transform shoppingList = scrollerShop.transform;
        shopItems = new List<GameObject>();
        List<Upgrade> upgrades = new List<Upgrade>();
        upgrades = GameCore.GetUpgradeList(_table.Table);
        foreach (Upgrade upgrade in upgrades)
        {
            GameObject item = Instantiate(buttonPrefab, shoppingList);
            Button button = item.GetComponent<Button>();
            button.onClick.AddListener(() => ShopClicked?.Invoke(upgrade));
        }
    }

    public void FlushShopItems()
    {
        foreach (GameObject button in shopItems)
        {
            Destroy(button);
        }
    }
}

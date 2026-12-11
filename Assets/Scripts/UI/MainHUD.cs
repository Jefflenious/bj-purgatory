using System;
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class MainHUD : MonoBehaviour
{
    #region Refrences
    [Header("Required GameObjects")]
    [SerializeField] private TextMeshProUGUI chipText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject cheatMenu;
    
    private BankManager _bankManager;
    private TableManager _tableManager;
    private List<GameObject> _menuList;
    public void Awake()
    {
        _menuList = new List<GameObject>();
        _menuList.Add(pauseMenu);
        _menuList.Add(optionsMenu);
        _menuList.Add(cheatMenu);
        _menuList.Add(pauseScreen);
    }
    #endregion

    #region Bind To GameMaster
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
    #endregion


    #region Button Functions

    public void UIChipUpdate()
    {
        chipText.text = "Chips: " + _bankManager.GetBalance(ChipColor.White);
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
    public void SetMenuActive(GameObject menu, bool? setTo = null)
    {
        if (setTo != null)
        {
            menu.SetActive(setTo.Value);
            return;
        }
        menu.SetActive(!menu.activeInHierarchy);
    }

    public List<GameObject> CheckActiveMenus()
    {
        List<GameObject> checkList = new  List<GameObject>();
        foreach (var VARIABLE in _menuList)
        {
            if(VARIABLE.activeInHierarchy)
                checkList.Add(VARIABLE);
        }
        return checkList;
    }

    public void MainMenuButton()
    {
        SetMenuActive(pauseMenu, true);
        SetMenuActive(pauseScreen, true);
    }

    public void ReturnButton()
    {
        List<GameObject> whatsActive = CheckActiveMenus();
        if(whatsActive.Contains(cheatMenu))
        {
            SetMenuActive(cheatMenu, false);
            SetMenuActive(pauseMenu, true);
        }
        else if (whatsActive.Contains(optionsMenu))
        {
            SetMenuActive(optionsMenu, false);
            SetMenuActive(pauseMenu, true);
        }
        else
        {
            SetMenuActive(pauseMenu, false);
            SetMenuActive(pauseScreen, false);
        }
    }

    public void OptionsButton()
    {
        SetMenuActive(pauseMenu, false);
        SetMenuActive(optionsMenu, true);
    }

    public void CheatMenuButton()
    {
        SetMenuActive(pauseMenu, false);
        SetMenuActive(cheatMenu, true);
    }

    public void QuitGameButton()
    {
        Application.Quit();
    }

    #endregion

}

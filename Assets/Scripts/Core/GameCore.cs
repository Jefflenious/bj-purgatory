using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class GameCore : MonoBehaviour
{
    public static GameCore Instance;
    [SerializeField] private Rules BaseRules;
    [SerializeField] private List<Upgrade> BaseUpgrades;
    [SerializeField] private List<Item> BaseItems;
    [SerializeField] private List<Table> TableVariations;

    public static Rules DefaultRules() => Instantiate(Instance.BaseRules);

    void Awake()
    {
        Instance = this;
        AssignIDToComponents();

    }

    public Table InitializeTable(Table tablePreset)
    {
        Table table = Instantiate(tablePreset);
        
        table.Rules = Instantiate(table.RulesPreset);
        table.PlayerCount = table.StartingPlayers;
        table.MaxBetAmount = table.StartingMaxBetAmount;
        
        table.Upgrades = new List<Upgrade>();

        Instance.AssignDefaultUpgrades(table);
        
        return table;

    }

    private void AssignDefaultUpgrades(Table table)
    {
        table.Upgrades = new List<Upgrade>();
        foreach (Upgrade upg in BaseUpgrades)
            table.Upgrades.Add(Instantiate(upg));
    }

    void AssignIDToComponents()
    {
        for (int i = 0; i < BaseUpgrades.Count; i++)
        {
            BaseUpgrades[i].ID = i;
        }

        for (int i = 0; i < BaseItems.Count; i++)
        {
            BaseItems[i].ID = i;
        }
    }

    public static Table GetTable(ChipColor? color, int? order)
    {
        foreach (Table table in Instance.TableVariations)
        {
            if (color != null && table.Color != color) continue;
            if (order != null && table.Order != order) continue;
            Table copy = Instance.InitializeTable(Instance.TableVariations[0]);
            return copy;
        }

        return Instance.InitializeTable(Instance.TableVariations[0]);
    }

    public void ApplyUpgrade(Table table, Upgrade upgrade, int amount = 1)
    {
        upgrade.Level = amount + upgrade.Level > upgrade.MaxLevel ? upgrade.MaxLevel : upgrade.Level + amount;
        if (amount > 1)
            ApplyUpgrade(table, upgrade, amount - 1);
        else
            ReprocessAllUpgrades(table);
        Debug.Log(upgrade.name + "upgraded to : " + upgrade.Level);
    }

    public void ReprocessAllUpgrades(Table table)
    {
        Rules oldRules = table.Rules;
        Rules newRules = Instantiate(table.RulesPreset);

        foreach (Upgrade upg in table.Upgrades)
        {
            if (upg == null) continue;

            switch (upg.Type)
            {
                case Upgrade.UpgradeType.PayoutIncrease: // Payout Multiplier
                    newRules.NormalWinPayout += upg.Value * newRules.NormalWinPayout;
                    newRules.BlackjackWinPayout += upg.Value * newRules.BlackjackWinPayout;
                    break;
                case Upgrade.UpgradeType.PlayerCapUnlock: // Player Cap
                    if (table.PlayerCount < upg.Value)
                        table.PlayerCount = Mathf.RoundToInt(upg.Value);
                    break;
                case Upgrade.UpgradeType.MaxBetIncrease: // Maximum Bet Cap
                    if (table.MaxBetAmount < upg.Value)
                        table.MaxBetAmount = Mathf.RoundToInt(upg.Value);
                    break;
                    
            }
        }
        table.Rules = newRules;
        
        if (oldRules != null && oldRules != table.RulesPreset)
            Destroy(oldRules);
    }

    public static List<Upgrade> GetUpgradeList(Table table)
    {
        List<Upgrade> lockCheck = new List<Upgrade>();
        List<Upgrade> output = new List<Upgrade>();
        foreach (Upgrade upg in Instance.BaseUpgrades)
        {
            if (upg.Locked)
                continue;
            lockCheck.Add(upg);
        }

        foreach (Upgrade upgrade in lockCheck)
        {
            Upgrade upg = table.Upgrades.Find(tableUpgrade => tableUpgrade.ID == upgrade.ID);
            output.Add(upg);
        }
        return output;
    }
}
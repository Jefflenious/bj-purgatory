using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[CreateAssetMenu(fileName = "Table", menuName = "Scriptable Objects/Table")]
public class Table : ScriptableObject
{
    [SerializeField] public string Name;
    [SerializeField] public string Description;
    [SerializeField] public int Order;
    [SerializeField] public Rules RulesPreset;
    [SerializeField] public ChipColor Color;
    [SerializeField] public int StartingMaxBetAmount;
    [SerializeField] public int StartingPlayers;

    public int PlayerCount;
    public int MaxBetAmount;
    public List<Upgrade> Upgrades;
    public Rules Rules;
    public Round gameInstance;
    public Hand DealerHand;
    public List<Hand> PlayerHands;
    public event System.Action RulesUpdated;
    
}

using UnityEngine;

[CreateAssetMenu(fileName = "Upgrade", menuName = "Scriptable Objects/Upgrade")]
public class Upgrade : ScriptableObject
{
    [SerializeField] private string Name;
    [SerializeField] [TextArea] private string Description;
    [SerializeField] public UpgradeType Type;
    [SerializeField] public float BaseCost;
    [SerializeField] public float BaseCostGrowth;
    [SerializeField] public float BaseValue;
    [SerializeField] public float BaseValueGrowth;
    [SerializeField] public float MaxLevel;
    [SerializeField] public bool Locked;
    
    public float Level;
    public int ID;

    public enum UpgradeType
    {
        LuckUpgrade, GameSpeed, PayoutIncrease,
        MaxBetIncrease, DeckCount, WinStreakMultiplier,
        PlayerCapUnlock, DealerStandOnNumber
    }
    
    public float Value =>  BaseValue + (BaseValueGrowth * Level);
}

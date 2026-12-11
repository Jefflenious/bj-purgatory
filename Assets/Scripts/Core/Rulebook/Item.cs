using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    [SerializeField] public string Name;
    [SerializeField] public string Description;
    [SerializeField] private ItemType Type;
    [SerializeField] public float BaseCost;
    [SerializeField] public int MaxLevel;
    
    public float Level;
    public int ID;

    private enum ItemType
    {
        Reveal, Shield, Discard,
        Takeback, Gamble, Gigajack
    }
}

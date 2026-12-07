using System.Collections.Generic;
using System;

public class BankManager
{
    public delegate List<Chip> BankCallHandler(ChipType type, List<Chip> chips = null, int request = 0);
    public event BankCallHandler CallBank;
    public event System.Action BalanceChanged;
    public List<ChipBank> Banks  {get; private set;}
    public BankManager()
    {
        Banks = new List<ChipBank>();
        foreach (ChipType type in System.Enum.GetValues(typeof(ChipType)))
        {Banks.Add(new ChipBank(new Chip(type)));}
    }
    public ChipBank GetBank(ChipType t)
    {
        foreach (ChipBank b in Banks)
        {
            if (b.BankType == t)
                return b;
        }
        return null;
    }

    // Bank Controls
    public List<Chip> TransferChips(int count, ChipType type)
    {
        ChipBank b = GetBank(type);
        if (GetBalance(b) < count)
            return null;
        List<Chip> c = b.sendChips(count);
        BalanceTick();
        return c;
    }
    public void ReceieveChips(List<Chip> chips)
    {
        // Sort them first
        Dictionary<ChipType, List<Chip>> piles = new Dictionary<ChipType, List<Chip>>();
        foreach(Chip c in chips)
        {
            if (!piles.ContainsKey(c.Type))
                piles[c.Type] = new List<Chip>();
            piles[c.Type].Add(c);
        }

        // Then we send
        foreach(var pile in piles)
            GetBank(pile.Key).getChips(pile.Value);

        BalanceTick();
    }
    public int GetBalance(ChipBank b) {return b.Chips.Count;              }
    public int GetBalance(ChipType t) {return GetBank(t).Chips.Count;     }
    public int GetBalance(Chip     c) {return GetBank(c.Type).Chips.Count;}
    public void BalanceTick()
    {
        BalanceChanged?.Invoke();
    }

    public void CreateTokens(int amount, ChipType type)
    {
        List<Chip> chips = new List<Chip>();
        Chip chip = new Chip(type);
        for (int i = 0; i < amount; i++)
        {
            chips.Add(chip);
        }
        ReceieveChips(chips);
    }

    public List<Chip> Called( ChipType type, List<Chip> chips = null, int request = 0)
    {
        if(chips != null)
            ReceieveChips(chips);
        if (request > 0)
            return TransferChips(request, type);
        return null;
    }
}

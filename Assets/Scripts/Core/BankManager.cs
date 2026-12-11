using System.Collections.Generic;
using System;

public class BankManager
{
    public delegate List<Chip> BankCallHandler(ChipColor color, List<Chip> chips = null, int request = 0);
    public event BankCallHandler CallBank;
    public event System.Action BalanceChanged;
    public List<ChipBank> Banks  {get; private set;}
    public BankManager()
    {
        Banks = new List<ChipBank>();
        foreach (ChipColor type in System.Enum.GetValues(typeof(ChipColor)))
        {Banks.Add(new ChipBank(new Chip(type)));}
    }
    public ChipBank GetBank(ChipColor t)
    {
        foreach (ChipBank b in Banks)
        {
            if (b.BankColor == t)
                return b;
        }
        return null;
    }

    // Bank Controls
    public List<Chip> TransferChips(int count, ChipColor color)
    {
        ChipBank b = GetBank(color);
        if (GetBalance(b) < count)
            return null;
        List<Chip> c = b.sendChips(count);
        BalanceTick();
        return c;
    }
    public void ReceieveChips(List<Chip> chips)
    {
        // Sort them first
        Dictionary<ChipColor, List<Chip>> piles = new Dictionary<ChipColor, List<Chip>>();
        foreach(Chip c in chips)
        {
            if (!piles.ContainsKey(c.Color))
                piles[c.Color] = new List<Chip>();
            piles[c.Color].Add(c);
        }

        // Then we send
        foreach(var pile in piles)
            GetBank(pile.Key).getChips(pile.Value);

        BalanceTick();
    }
    public int GetBalance(ChipBank b) {return b.Chips.Count;              }
    public int GetBalance(ChipColor t) {return GetBank(t).Chips.Count;     }
    public int GetBalance(Chip     c) {return GetBank(c.Color).Chips.Count;}
    public void BalanceTick()
    {
        BalanceChanged?.Invoke();
    }

    public void CreateTokens(int amount, ChipColor color)
    {
        List<Chip> chips = new List<Chip>();
        Chip chip = new Chip(color);
        for (int i = 0; i < amount; i++)
        {
            chips.Add(chip);
        }
        ReceieveChips(chips);
    }

    public List<Chip> Called( ChipColor color, List<Chip> chips = null, int request = 0)
    {
        if(chips != null)
            ReceieveChips(chips);
        if (request > 0)
            return TransferChips(request, color);
        return null;
    }
}

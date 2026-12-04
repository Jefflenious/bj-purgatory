using System.Collections.Generic;
using System;

public class BankManager
{
    public List<ChipBank> Banks  {get; private set;}
    public BankManager()
    {
        // Initiate all banks
        Banks = new List<ChipBank>();
        foreach (ChipType type in System.Enum.GetValues(typeof(ChipType)))
        {ChipBank b = new ChipBank(0, type); Banks.Add(b);}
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
    public int TransferChips(int count, ChipType type)
    {
        ChipBank b = GetBank(type);
        if (GetBalance(b) > count)
            return 0;
        b.getChips(count);
        BalanceTick();
        return count;
    }
    public int ReceieveChips(int count, ChipType type)
    {
        ChipBank b = GetBank(type);
        b.sendChips(count);
        BalanceTick();
        return count;
    }
    public int GetBalance(ChipBank b)
    {return b.ChipCount;}
    public void BalanceTick()
    {
        foreach (ChipBank b in Banks)
            return;
    }
}

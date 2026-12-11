using System.Collections.Generic;

public class ChipBank
{
    public List<Chip> Chips;
    public ChipColor BankColor;

    public ChipBank(Chip chip)
        {Chips = new List<Chip>(); BankColor = chip.Color;}
    public bool getChips(List<Chip> incomingchips)
        {
        foreach (Chip c in incomingchips)
            if (c.Color != BankColor) return false;
        Chips.AddRange(incomingchips);
        return true;
        }
    public List<Chip> sendChips(int outgoingchips)
        {List<Chip> c = Chips.GetRange(Chips.Count - outgoingchips, outgoingchips);
        Chips.RemoveRange(Chips.Count - outgoingchips, outgoingchips);
        return c;}
}

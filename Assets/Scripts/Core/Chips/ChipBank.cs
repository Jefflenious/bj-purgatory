using System.Collections.Generic;

public class ChipBank
{
    public List<Chip> Chips;
    public ChipType BankType;

    public ChipBank(Chip chip)
        {Chips = new List<Chip>(); BankType = chip.Type;}
    public bool getChips(List<Chip> incomingchips)
        {
            foreach (Chip c in incomingchips)
                if (c.Type != BankType) return false;
            Chips.AddRange(incomingchips);
            return true;
        }
    public List<Chip> sendChips(int outgoingchips)
        {List<Chip> c = Chips.GetRange(Chips.Count - outgoingchips, outgoingchips);
        Chips.RemoveRange(Chips.Count - outgoingchips, outgoingchips);
        return c;}
}

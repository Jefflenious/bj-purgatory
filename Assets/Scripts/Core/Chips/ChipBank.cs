
public class ChipBank
{
    public int ChipCount;
    public ChipType BankType;

    public ChipBank(int count, ChipType color)
        {ChipCount = count; BankType = color;}
    public void getChips(int chips)
        {ChipCount += chips;}
    public void sendChips(int chips)
        {ChipCount -= chips;}
}

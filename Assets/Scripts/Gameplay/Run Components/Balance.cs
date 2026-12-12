
using System;

public class Balance
{
    #region Variables & Construct
    private readonly Chip[] _banks = new Chip[Enum.GetValues(typeof(ChipColor)).Length];
    public event System.Action BalanceUpdated;

    public Balance()
    {
        for (int i = 0; i < _banks.Length; i++)
        {
            _banks[i].Color = (ChipColor)i;
            _banks[i].Amount = 0;
        }
    }
    #endregion

    #region Internal Banking
    private long Check(Chip bank) => bank.Amount;
    private Chip Bank(ChipColor color) => _banks[(int)color];
    private long Remove(Chip bank, long amount) => bank.Amount - amount;
    private long Add(Chip bank, long amount) => bank.Amount + amount;
    #endregion

    #region Public API

    

    #endregion



}

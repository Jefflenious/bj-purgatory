using UnityEngine;

public readonly struct Score
{
    public readonly int Total;
    public readonly int Softness;
    public readonly bool IsSoft;

    public Score(int amount, int howSoft)
    {
        Total = amount;
        Softness = howSoft;
        if (Softness > 0)
            IsSoft = true;
        else
            IsSoft = false;
        
    }
}

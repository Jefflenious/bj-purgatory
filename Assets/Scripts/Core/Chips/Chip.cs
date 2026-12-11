using System.Collections.Generic;

public enum ChipColor
    {White, LightBlue, Red, Orange, Green, Black, DarkBlue, Purple, Demonic}

public class Chip
{
    public ChipColor Color;
        public Chip(ChipColor color) {Color = color;}
}

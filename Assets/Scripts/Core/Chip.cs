using System.Collections.Generic;

public enum ChipType
    {White, LightBlue, Red, Orange, Green, Black, DarkBlue, Purple, Demonic}

public class Chip
{
    public ChipType Type;
        public Chip(ChipType color) {Type = color;}
}

using System;

public enum Team { Player, Enemy }

// Які цілі може атакувати юніт / до якого типу належить ціль.
[Flags]
public enum TargetMask
{
    None     = 0,
    Ground   = 1,
    Air      = 2,
    Building = 4
}

public static class TeamExtensions
{
    public static Team Opposite(this Team t) => t == Team.Player ? Team.Enemy : Team.Player;
}

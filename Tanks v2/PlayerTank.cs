// PlayerTank.cs
using System.Collections.Generic;

public class PlayerTank : Tank
{
    public PlayerTank(int x, int y)
        : base(x, y, Direction.Up, Tanks_v2.Properties.Resources.player_tank)
    {
    }

    public override void UpdateAI(List<Wall> walls, List<Tank> tanks, PlayerTank player) { }
}
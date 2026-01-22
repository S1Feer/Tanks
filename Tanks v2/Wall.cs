// Wall.cs
using System.Drawing;
using Tanks_v2;

public enum WallType { Destructible, Indestructible }

public class Wall
{
    public int X { get; set; }
    public int Y { get; set; }
    public WallType Type { get; set; }
    public SpriteBox SpriteBox { get; set; }

    public Wall(int x, int y, WallType type)
    {
        X = x;
        Y = y;
        Type = type;
        Image image = type == WallType.Destructible
            ? Tanks_v2.Properties.Resources.brick_wall
            : Tanks_v2.Properties.Resources.steel_wall;

        SpriteBox = new SpriteBox
        {
            Size = new Size(Form1.TILE_SIZE, Form1.TILE_SIZE),
            Location = new Point(x * Form1.TILE_SIZE, y * Form1.TILE_SIZE),
            Image = image,
            Visible = true
        };
    }
}
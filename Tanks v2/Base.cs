// Base.cs
using System.Drawing;
using Tanks_v2;

public class Base
{
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsDestroyed { get; set; }
    public SpriteBox SpriteBox { get; set; }

    public Base(int x, int y)
    {
        X = x;
        Y = y;
        SpriteBox = new SpriteBox
        {
            Size = new Size(Form1.TILE_SIZE, Form1.TILE_SIZE),
            Location = new Point(x * Form1.TILE_SIZE, y * Form1.TILE_SIZE),
            Image = Tanks_v2.Properties.Resources.game_base,
            Visible = true
        };
    }
}
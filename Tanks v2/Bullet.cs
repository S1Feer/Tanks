// Bullet.cs
using System.Drawing;

public enum Direction { Up, Down, Left, Right }

public class Bullet
{
    public Tank Owner { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public Direction Dir { get; set; }
    public SpriteBox SpriteBox { get; set; }
    public bool IsAlive { get; set; } = true;

    public Bullet(int x, int y, Direction dir, Tank owner = null)
    {
        X = x;
        Y = y;
        Dir = dir;
        Owner = owner;
        SpriteBox = new SpriteBox
        {
            Size = new Size(12, 12),
            Location = new Point(x, y),
            Image = Tanks_v2.Properties.Resources.bullet,
            Visible = true
        };
    }

    public void Move()
    {
        int speed = 5;
        switch (Dir)
        {
            case Direction.Up: Y -= speed; break;
            case Direction.Down: Y += speed; break;
            case Direction.Left: X -= speed; break;
            case Direction.Right: X += speed; break;
        }
        SpriteBox.Location = new Point(X, Y);
    }
}
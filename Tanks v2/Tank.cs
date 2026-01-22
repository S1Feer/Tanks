// Tank.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using Tanks_v2;

public abstract class Tank
{
    public int X { get; set; }
    public int Y { get; set; }
    public Direction Dir { get; set; }
    public SpriteBox SpriteBox { get; set; }
    public DateTime LastShotTime { get; set; } = DateTime.MinValue;
    private Image originalImage;

    protected Tank(int x, int y, Direction initialDir, Image spriteImage)
    {
        X = x;
        Y = y;
        Dir = initialDir;
        originalImage = spriteImage;
        SpriteBox = new SpriteBox
        {
            Size = new Size(Form1.TILE_SIZE, Form1.TILE_SIZE),
            Location = new Point(x, y),
            Image = (Image)spriteImage.Clone(),
            Visible = true
        };
        RotateImage();
    }

    public void RotateImage()
    {
        if (SpriteBox.Image != null && SpriteBox.Image != originalImage)
        {
            SpriteBox.Image.Dispose();
        }
        
        var img = (Image)originalImage.Clone();
        switch (Dir)
        {
            case Direction.Up:
                break;
            case Direction.Down:
                img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                break;
            case Direction.Left:
                img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                break;
            case Direction.Right:
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                break;
        }
        SpriteBox.Image = img;
    }

    public bool CanShootNow()
    {
        var elapsed = DateTime.Now - LastShotTime;
        return elapsed.TotalSeconds >= 1.2;
    }

    public Bullet Shoot()
    {
        if (!CanShootNow()) return null;

        LastShotTime = DateTime.Now;

        int centerX = X + Form1.TILE_SIZE / 2;
        int centerY = Y + Form1.TILE_SIZE / 2;
        int offset = Form1.TILE_SIZE / 2 + 4;
        int bx = centerX, by = centerY;

        switch (Dir)
        {
            case Direction.Up: by -= offset; break;
            case Direction.Down: by += offset; break;
            case Direction.Left: bx -= offset; break;
            case Direction.Right: bx += offset; break;
        }

        return new Bullet(bx - 4, by - 4, Dir, this);
    }

    public virtual void UpdateAI(List<Wall> walls, List<Tank> tanks, PlayerTank player) { }
}
// EnemyTank.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using Tanks_v2;

public class EnemyTank : Tank
{
    private static readonly Random GlobalRandom = new Random();
    private readonly Random instanceRandom;

    public EnemyTank(int x, int y)
        : base(x, y, (Direction)GlobalRandom.Next(0, 4), Tanks_v2.Properties.Resources.enemy_tank)
    {
        instanceRandom = new Random(GlobalRandom.Next());
    }

    public override void UpdateAI(List<Wall> walls, List<Tank> tanks, PlayerTank player)
    {
        var rnd = instanceRandom;

        if (rnd.Next(0, 25) == 0)
        {
            Dir = (Direction)rnd.Next(0, 4);
            RotateImage();
        }

        int step = 2;
        int newX = X, newY = Y;
        switch (Dir)
        {
            case Direction.Up: newY -= step; break;
            case Direction.Down: newY += step; break;
            case Direction.Left: newX -= step; break;
            case Direction.Right: newX += step; break;
        }

        if (newX < 0 || newY < 0 ||
            newX > Form1.GAME_WIDTH - Form1.TILE_SIZE ||
            newY > Form1.GAME_HEIGHT - Form1.TILE_SIZE)
        {
            Dir = (Direction)rnd.Next(0, 4);
            RotateImage();
            return;
        }

        Rectangle newRect = new Rectangle(newX, newY, Form1.TILE_SIZE, Form1.TILE_SIZE);
        bool canMove = true;

        foreach (var wall in walls)
        {
            Rectangle wallRect = new Rectangle(
                wall.X * Form1.TILE_SIZE,
                wall.Y * Form1.TILE_SIZE,
                Form1.TILE_SIZE,
                Form1.TILE_SIZE);
            if (newRect.IntersectsWith(wallRect))
            {
                canMove = false;
                break;
            }
        }

        foreach (var tank in tanks)
        {
            if (tank == this) continue;
            Rectangle tankRect = new Rectangle(tank.X, tank.Y, Form1.TILE_SIZE, Form1.TILE_SIZE);
            if (newRect.IntersectsWith(tankRect))
            {
                canMove = false;
                break;
            }
        }

        if (canMove)
        {
            X = newX;
            Y = newY;
            SpriteBox.Location = new Point(X, Y);
        }
        else
        {
            if (rnd.Next(0, 10) == 0)
            {
                Dir = (Direction)rnd.Next(0, 4);
                RotateImage();
            }
        }
    }
}
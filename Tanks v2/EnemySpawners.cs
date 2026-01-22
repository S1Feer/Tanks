// EnemySpawner.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using Tanks_v2;

public class EnemySpawner
{
    private Queue<Point> spawnPoints = new Queue<Point>();
    public int maxEnemies = 5;
    public int spawnedCount = 0;

    public EnemySpawner()
    {
        spawnPoints.Enqueue(new Point(3 * Form1.TILE_SIZE, 0));
        spawnPoints.Enqueue(new Point(5 * Form1.TILE_SIZE, 0));
        spawnPoints.Enqueue(new Point(7 * Form1.TILE_SIZE, 0));
    }

    public EnemyTank TrySpawn()
    {
        if (spawnedCount >= maxEnemies || spawnPoints.Count == 0) return null;

        var point = spawnPoints.Dequeue();
        spawnedCount++;
        spawnPoints.Enqueue(point);
        return new EnemyTank(point.X, point.Y);
    }

    public void Reset()
    {
        spawnedCount = 0;
    }
}
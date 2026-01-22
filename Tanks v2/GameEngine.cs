// GameEngine.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using Tanks_v2;

public class GameEngine
{
    public PlayerTank Player { get; private set; }
    public List<Tank> Tanks { get; private set; } = new List<Tank>();
    public List<Bullet> Bullets { get; private set; } = new List<Bullet>();
    public List<Wall> Walls { get; private set; } = new List<Wall>();
    public Base GameBase { get; private set; }
    public EnemySpawner Spawner { get; private set; } = new EnemySpawner();
    public int currentLevel = 0;
    public bool IsGameOver { get; private set; } = false;
    public int Score { get; private set; } = 0; // ← ЕДИНСТВЕННОЕ ОБЪЯВЛЕНИЕ
    private List<SoundPlayer> activeSoundPlayers = new List<SoundPlayer>();

    private Timer gameTimer;
    private Form1 form;
    private string playerName;

    public GameEngine(Form1 mainForm, string name)
    {
        form = mainForm;
        playerName = name;
        LoadLevel(currentLevel);
    }

    public void LoadLevel(int levelIndex)
    {
        foreach (var tank in Tanks)
            form.Controls.Remove(tank.SpriteBox);
        foreach (var wall in Walls)
            form.Controls.Remove(wall.SpriteBox);
        foreach (var bullet in Bullets)
            form.Controls.Remove(bullet.SpriteBox);
        if (GameBase != null)
            form.Controls.Remove(GameBase.SpriteBox);

        Tanks.Clear();
        Bullets.Clear();
        Walls.Clear();
        Spawner.Reset();

        var map = LevelLoader.LoadLevel(levelIndex);
        int playerStartX = -1, playerStartY = -1;

        for (int y = 0; y < Form1.MAP_HEIGHT; y++)
        {
            for (int x = 0; x < Form1.MAP_WIDTH; x++)
            {
                char c = map[y, x];
                if (c == '1')
                {
                    var wall = new Wall(x, y, WallType.Destructible);
                    Walls.Add(wall);
                    form.Controls.Add(wall.SpriteBox);
                }
                else if (c == '2')
                {
                    var wall = new Wall(x, y, WallType.Indestructible);
                    Walls.Add(wall);
                    form.Controls.Add(wall.SpriteBox);
                }
                else if (c == 'B')
                    GameBase = new Base(x, y);
                else if (c == 'P')
                {
                    playerStartX = x;
                    playerStartY = y;
                }
            }
        }

        if (GameBase != null)
            form.Controls.Add(GameBase.SpriteBox);

        // Use the player start position from the level data, or default if not found
        int playerX = (playerStartX != -1) ? playerStartX * Form1.TILE_SIZE : 6 * Form1.TILE_SIZE;
        int playerY = (playerStartY != -1) ? playerStartY * Form1.TILE_SIZE : 11 * Form1.TILE_SIZE;

        Player = new PlayerTank(playerX, playerY);
        Tanks.Add(Player);
        form.Controls.Add(Player.SpriteBox);
    }

    public void Start()
    {
        gameTimer = new Timer { Interval = 30 };
        gameTimer.Tick += OnGameTick;
        gameTimer.Start();
    }

    private bool CanMoveTo(int x, int y, Tank except = null)
    {
        Rectangle newRect = new Rectangle(x, y, Form1.TILE_SIZE, Form1.TILE_SIZE);

        if (x < 0 || y < 0 ||
            x > Form1.GAME_WIDTH - Form1.TILE_SIZE ||
            y > Form1.GAME_HEIGHT - Form1.TILE_SIZE)
            return false;

        foreach (var wall in Walls)
        {
            Rectangle wallRect = new Rectangle(
                wall.X * Form1.TILE_SIZE,
                wall.Y * Form1.TILE_SIZE,
                Form1.TILE_SIZE,
                Form1.TILE_SIZE);
            if (newRect.IntersectsWith(wallRect))
                return false;
        }

        if (GameBase != null && !GameBase.IsDestroyed)
        {
            Rectangle baseRect = new Rectangle(
                GameBase.X * Form1.TILE_SIZE,
                GameBase.Y * Form1.TILE_SIZE,
                Form1.TILE_SIZE,
                Form1.TILE_SIZE);
            if (newRect.IntersectsWith(baseRect))
                return false;
        }

        foreach (var tank in Tanks)
        {
            if (tank == except) continue;
            Rectangle tankRect = new Rectangle(tank.X, tank.Y, Form1.TILE_SIZE, Form1.TILE_SIZE);
            if (newRect.IntersectsWith(tankRect))
                return false;
        }

        return true;
    }

    private void OnGameTick(object sender, EventArgs e)
    {
        if (IsGameOver) return;

        foreach (var tank in Tanks.ToList())
        {
            if (tank is EnemyTank enemy)
            {
                enemy.UpdateAI(Walls, Tanks, Player);

                if (enemy.CanShootNow() && form.rnd.Next(0, 100) == 0)
                {
                    var bullet = enemy.Shoot();
                    if (bullet != null)
                    {
                        Bullets.Add(bullet);
                        form.Controls.Add(bullet.SpriteBox);
                        PlaySound("shoot");
                    }
                }
            }
        }

        if (Spawner.spawnedCount < Spawner.maxEnemies &&
            Tanks.Count(t => t is EnemyTank) < 4 &&
            form.rnd.Next(0, 70) == 0)
        {
            var enemy = Spawner.TrySpawn();
            if (enemy != null)
            {
                Tanks.Add(enemy);
                form.Controls.Add(enemy.SpriteBox);
            }
        }

        foreach (var bullet in Bullets.ToList())
        {
            bullet.Move();

            if (bullet.X < 0 || bullet.X > Form1.GAME_WIDTH ||
                bullet.Y < 0 || bullet.Y > Form1.GAME_HEIGHT)
            {
                bullet.IsAlive = false;
                continue;
            }

            foreach (var wall in Walls.ToList())
            {
                Rectangle wallRect = new Rectangle(
                    wall.X * Form1.TILE_SIZE,
                    wall.Y * Form1.TILE_SIZE,
                    Form1.TILE_SIZE,
                    Form1.TILE_SIZE);
                if (wallRect.Contains(bullet.X, bullet.Y))
                {
                    if (wall.Type == WallType.Destructible)
                    {
                        Walls.Remove(wall);
                        form.Controls.Remove(wall.SpriteBox);
                        PlaySound("hit");
                    }
                    bullet.IsAlive = false;
                    break;
                }
            }

            if (GameBase != null && !GameBase.IsDestroyed)
            {
                Rectangle baseRect = new Rectangle(
                    GameBase.X * Form1.TILE_SIZE,
                    GameBase.Y * Form1.TILE_SIZE,
                    Form1.TILE_SIZE,
                    Form1.TILE_SIZE);
                if (baseRect.Contains(bullet.X, bullet.Y))
                {
                    GameBase.IsDestroyed = true;
                    PlaySound("explosion");
                    EndGame("База уничтожена! Игра окончена.");
                    bullet.IsAlive = false;
                }
            }

            foreach (var tank in Tanks.ToList())
            {
                if (bullet.Owner == tank) continue;

                Rectangle tankRect = new Rectangle(tank.X, tank.Y, Form1.TILE_SIZE, Form1.TILE_SIZE);
                if (tankRect.Contains(bullet.X, bullet.Y))
                {
                    if (tank is EnemyTank)
                    {
                        Tanks.Remove(tank);
                        form.Controls.Remove(tank.SpriteBox);
                        PlaySound("explosion");
                        bullet.IsAlive = false;
                        Score++; 
                    }
                    else if (tank is PlayerTank)
                    {
                        PlaySound("explosion");
                        EndGame("Ваш танк взорван. Игра окончена!");
                        bullet.IsAlive = false;
                    }
                    break;
                }
            }
        }

        foreach (var bullet in Bullets.Where(b => !b.IsAlive).ToList())
        {
            form.Controls.Remove(bullet.SpriteBox);
        }
        Bullets.RemoveAll(b => !b.IsAlive);

        if (Spawner.spawnedCount >= Spawner.maxEnemies &&
            Tanks.All(t => t is PlayerTank))
        {
            if (currentLevel < 4)
            {
                currentLevel++;
                LoadLevel(currentLevel);
                form.Invoke((MethodInvoker)(() =>
                {
                    MessageBox.Show($"Уровень {currentLevel + 1} начат!");
                }));
            }
            else
            {
                EndGame("Победа! Все уровни пройдены!");
            }
        }
    }

    private void PlaySound(string name)
    {
        try
        {
            SoundPlayer player = null;
            switch (name)
            {
                case "explosion":
                    player = new SoundPlayer(Tanks_v2.Properties.Resources.explosion);
                    break;
                case "hit":
                    player = new SoundPlayer(Tanks_v2.Properties.Resources.hit);
                    break;
                case "shoot":
                    player = new SoundPlayer(Tanks_v2.Properties.Resources.shoot);
                    break;
                default:
                    return;
            }
            activeSoundPlayers.Add(player);
            player.Play();
            var timer = new Timer();
            timer.Interval = 1000; 
            timer.Tick += (s, e) => {
                timer.Stop();
                timer.Dispose();
                if (activeSoundPlayers.Contains(player))
                    activeSoundPlayers.Remove(player);
            };
            timer.Start();
        }
        catch { }
    }

    private void EndGame(string message)
    {
        if (IsGameOver) return;
        IsGameOver = true;
        gameTimer.Stop();
        form.Invoke((MethodInvoker)delegate
        {
            MessageBox.Show(message);
            form.GameOver(Score);
        });
    }

    public void HandleInput(Direction? moveDir, bool shoot)
    {
        if (IsGameOver) return;

        if (moveDir.HasValue)
        {
            int newX = Player.X;
            int newY = Player.Y;
            switch (moveDir.Value)
            {
                case Direction.Up: newY -= 4; break;
                case Direction.Down: newY += 4; break;
                case Direction.Left: newX -= 4; break;
                case Direction.Right: newX += 4; break;
            }

            if (CanMoveTo(newX, newY, Player))
            {
                Player.X = newX;
                Player.Y = newY;
                Player.SpriteBox.Location = new Point(Player.X, Player.Y);
                Player.Dir = moveDir.Value;
                Player.RotateImage();
            }
        }

        if (shoot && Player.CanShootNow())
        {
            var bullet = Player.Shoot();
            if (bullet != null)
            {
                Bullets.Add(bullet);
                form.Controls.Add(bullet.SpriteBox);
                PlaySound("shoot");
            }
        }
    }

    public void Pause()
    {
        gameTimer.Stop();
    }

    public void Resume()
    {
        if (!IsGameOver)
            gameTimer.Start();
    }
}
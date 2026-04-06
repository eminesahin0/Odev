using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

class Program
{
    static int width = 40;
    static int height = 20;

    static int playerX = 20;
    static int playerY = 18;

    static int score = 0;
    static bool gameOver = false;

    static List<(int x, int y, char symbol)> items = new List<(int, int, char)>();

    static Random rnd = new Random();

    static string logFile = "log.txt";

    static void Log(string message)
    {
        File.AppendAllText(logFile, message + "\n");
    }

    static void Main()
    {
        Console.CursorVisible = false;

        DateTime startTime = DateTime.Now;

        while (!gameOver)
        {
            HandleInput();
            Update();
            Draw();

            if ((DateTime.Now - startTime).TotalSeconds > 30)
            {
                gameOver = true;
                Log("GAME OVER → time up score=" + score);
            }

            Thread.Sleep(100);
        }

        Console.Clear();
        Console.WriteLine("Oyun Bitti! Skor: " + score);
        Log("GAME OVER → final score=" + score);
    }

    static void HandleInput()
    {
        if (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true).Key;

            int oldX = playerX;

            if (key == ConsoleKey.LeftArrow && playerX > 0)
                playerX--;
            if (key == ConsoleKey.RightArrow && playerX < width - 1)
                playerX++;

            Log($"INPUT → key={key} playerX={playerX} playerY={playerY}");

            if (oldX != playerX)
                Log($"MOVE → newX={playerX}");
        }
    }

    static void Update()
    {
        // Yeni obje oluştur
        if (rnd.Next(0, 5) == 0)
        {
            int x = rnd.Next(0, width);
            char symbol = rnd.Next(0, 2) == 0 ? '*' : 'O';

            items.Add((x, 0, symbol));
            Log($"UPDATE → itemSpawned x={x} y=0");
        }

        // Objeleri hareket ettir
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            item.y++;
            items[i] = item;

            Log($"UPDATE → itemMoved x={item.x} y={item.y}");

            // Çarpışma kontrolü
            if (item.x == playerX && item.y == playerY)
            {
                score++;
                Log($"COLLISION → score={score}");
                items.RemoveAt(i);
                i--;
                continue;
            }

            // Ekran dışı sil
            if (item.y >= height)
            {
                items.RemoveAt(i);
                i--;
            }
        }
    }

    static void Draw()
    {
        Console.SetCursorPosition(0, 0);

        char[,] screen = new char[width, height];

        // Boşluk doldur
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                screen[x, y] = ' ';

        // Objeler
        foreach (var item in items)
        {
            if (item.y < height)
                screen[item.x, item.y] = item.symbol;
        }

        // Oyuncu
        screen[playerX, playerY] = '@';

        // Çizdir
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                Console.Write(screen[x, y]);
            Console.WriteLine();
        }

        Console.WriteLine("Skor: " + score);
    }
}
using System;
using System.IO;

namespace maze_runner
{
    internal class Program
    {
        static Level level = null!;
        static Player player = new Player();
        static int currentLevel = 0;
        static int[] movesPerLevel = new int[Levels.Count];
        static bool gameCompleted;
        static void Main(string[] args)
        {
            LoadLevel(currentLevel);
            bool running = true;
            while (running && !gameCompleted)
            {
                Draw();
                if (!TryReadKey(out ConsoleKey key))
                {
                    break;
                }
                switch (key)
                {
                    case ConsoleKey.W:
                        TryMove(0, -1);
                        break;
                    case ConsoleKey.S:
                        TryMove(0, 1);
                        break;
                    case ConsoleKey.A:
                        TryMove(-1, 0);
                        break;
                    case ConsoleKey.D:
                        TryMove(1, 0);
                        break;
                    case ConsoleKey.R:
                        LoadLevel(currentLevel);
                        break;
                    case ConsoleKey.Q:
                    case ConsoleKey.Escape:
                        running = false;
                        break;
                }
            }
        }

        static void LoadLevel(int index)
        {
            level = Levels.Get(index);
            player.Reset(level.StartX, level.StartY);
        }

        static void Draw()
        {
            ClearConsole();
            Console.WriteLine($"MAZE   Level: {currentLevel + 1}/{Levels.Count}   Moves: {player.Moves}");
            for (int row = 0; row < level.Map.GetLength(0); row++)
            {
                for (int col = 0; col < level.Map.GetLength(1); col++)
                {
                    Console.Write(row == player.Y && col == player.X ? 'P' : level.Map[row, col]);
                }
                Console.WriteLine();
            }

            Console.WriteLine($"Key: {(player.HasKey ? "YES" : "NO")} | Door: {(player.DoorOpened ? "OPEN" : "LOCKED")}");
            Console.WriteLine("WASD: Move | R: Restart | Q: Exit");
            Console.WriteLine("P - player; S - start; K - key; D - door; E - exit; # - wall");
        }
        static void ClearConsole()
        {
            if (Console.IsOutputRedirected)
            {
                Console.WriteLine();
                return;
            }
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                Console.WriteLine();
            }
        }
        static bool TryReadKey(out ConsoleKey key)
        {
            if (!Console.IsInputRedirected)
            {
                key = Console.ReadKey(true).Key;
                return true;
            }
            while (true)
            {
                int input = Console.Read();
                if (input == -1)
                {
                    key = default;
                    return false;
                }

                switch (char.ToUpperInvariant((char)input))
                {
                    case 'W':
                        key = ConsoleKey.W;
                        return true;
                    case 'A':
                        key = ConsoleKey.A;
                        return true;
                    case 'S':
                        key = ConsoleKey.S;
                        return true;
                    case 'D':
                        key = ConsoleKey.D;
                        return true;
                    case 'R':
                        key = ConsoleKey.R;
                        return true;
                    case 'Q':
                        key = ConsoleKey.Q;
                        return true;
                    case '\u001b':
                        key = ConsoleKey.Escape;
                        return true;
                }
            }
        }

        static bool CanMove(int x, int y)
        {
            if (x < 0 || x >= level.Map.GetLength(1) ||
                y < 0 || y >= level.Map.GetLength(0))
            {
                return false;
            }

            char tile = level.Map[y, x];

            if (tile == '#') return false;
            if (tile == 'D' && !player.HasKey) return false;
            if (tile == 'E' && !player.DoorOpened) return false;

            return true;
        }

        static void TryMove(int dx, int dy)
        {
            int newX = player.X + dx;
            int newY = player.Y + dy;

            // blocked moves are not counted
            if (!CanMove(newX, newY))
            {
                return;
            }

            char destination = level.Map[newY, newX];

            player.X = newX;
            player.Y = newY;
            player.Moves++;

            if (destination == 'K')
            {
                player.HasKey = true;
                level.Map[newY, newX] = '.';     
            }
            else if (destination == 'D')
            {
                player.HasKey = false;          
                player.DoorOpened = true;
                level.Map[newY, newX] = '.';    
            }
            else if (destination == 'E')
            {
                NextLevel();
            }
        }

        static void NextLevel()
        {
            movesPerLevel[currentLevel] = player.Moves;

            if (currentLevel + 1 < Levels.Count)
            {
                currentLevel++;
                LoadLevel(currentLevel);
                return;
            }

            gameCompleted = true;
            ShowEndScreen();
        }

        static void ShowEndScreen()
        {
            ClearConsole();
            Console.WriteLine("Congratulations! You've completed all levels!");
            Console.WriteLine("Moves per level:");
            for (int i = 0; i <= 4; i++)
            {
                Task.Delay(100);
                Console.WriteLine(""); 
                Console.Write(".");
            }
            Console.WriteLine("Thinking");
            for (int i = 0; i < 6; i++)
            {
                Task.Delay(100);
                Console.Write(".");
            }
            Console.WriteLine("I dont get paid enough for this");
        }
    }
}
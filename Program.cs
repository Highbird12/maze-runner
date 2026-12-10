using System;

namespace maze_runner
{
    internal class Program
    {
        static Level level;
        static Player player = new Player();
        static int currentLevel = 0;
        static int[] movesPerLevel = new int[Levels.Count];

        static void Main(string[] args)
        {
            LoadLevel(currentLevel);

            bool running = true;
            while (running)
            {
                Draw();
                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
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
                        level.Reset();
                        player.Reset(level.StartX, level.StartY);
                        break;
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
            Console.Clear();
           
        }

        static void TryMove(int dx, int dy)
        {
           
        }

        static void NextLevel()
        {
        }

        static void ShowEndScreen()
        {
          
        }
    }
}
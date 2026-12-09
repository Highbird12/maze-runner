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

               
            }
        }

        static void LoadLevel(int index)
        {
            // TODO: level = Levels.Get(index);
            // TODO: player.Reset(level.StartX, level.StartY);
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
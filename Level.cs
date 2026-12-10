namespace maze_runner
{
    public class Level
    {
        private char[,] original;   //restart
        public char[,] Map { get; private set; } = null!;   // workin map

        public int StartX { get; private set; }
        public int StartY { get; private set; }

        public Level(string[] lines)
        {
            original = new char[lines.Length, lines[0].Length];
            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[0].Length; x++)
                {
                    original[y, x] = lines[y][x];
                }
            }
            StartX = -1;
            StartY = -1;
            for (int y = 0; y < lines.Length; y++)
            {
                for (int x = 0; x < lines[0].Length; x++)
                {
                    if (original[y, x] == 'S')
                    {
                        StartX = x;
                        StartY = y;
                    }
                }
            }
            Reset();

        }

        public void Reset()
        {
            Map = new char[original.GetLength(0), original.GetLength(1)];
            for (int y = 0; y < original.GetLength(0); y++)
            {
                for (int x = 0; x < original.GetLength(1); x++)
                {
                    Map[y, x] = original[y, x];
                }
            }
           
        }
    }
}
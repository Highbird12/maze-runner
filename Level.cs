namespace maze_runner
{
    public class Level
    {
        private char[,] original;   //restart
        public char[,] Map { get; private set; }   // workin map

        public int StartX { get; private set; }
        public int StartY { get; private set; }

        public Level(string[] lines)
        {
            original = new char[lines.Length, lines[0].Length];
            
         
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
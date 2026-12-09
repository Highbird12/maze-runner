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
            // TODO: make Map a fresh COPY of original 
        }
    }
}
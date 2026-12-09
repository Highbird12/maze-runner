namespace maze_runner
{
    public class Player
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool HasKey { get; set; }
        public int Moves { get; set; }

        public void Reset(int startX, int startY)
        {
            X = startX;
            Y = startY;
            HasKey = false;
            Moves = 0;
        }
    }
}
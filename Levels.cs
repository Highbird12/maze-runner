
namespace maze_runner
{
    public static class Levels
    {
        private static string[][] maps = new string[][]
        { new string[]{
            "############",
            "#S.....#...#",
            "#.####.#.#.#",
            "#.#....#.#K#",
            "#.#.##.#...#",
            "####.....#.#",
            "#E.D.......#",
            "############"
        },
        
        new string[]{
            "############",
            "#S...#.....#",
            "#.#.##.###.#",
            "#.#..K.#...#",
            "#.####.#.###",
            "#......#.#E#",
            "#........D.#",
            "############"
        }
    
    };
    public static int Count => maps.Length;
     public static Level Get(int index)
        {
            return new Level(maps[index]);
        }

       

    }
}

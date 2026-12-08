

namespace Common
{
    public static class MapHelper
    {
        public static void PrintMap(string[,] map)
        {
            int width = map.Cast<string>().Max(s => s.Length);

            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    Console.Write(map[y, x].PadLeft(width + 1));
                }
                Console.WriteLine();
            }
        }
    }
}

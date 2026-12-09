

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

        public static void PrintMap(char[,] map)
        {
            int width = map.Cast<string>().Max(s => s.Length);

            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    Console.Write(map[y, x]);
                }
                Console.WriteLine();
            }
        }

        public static char[,] GenerateMap(string[] input, int edgeThickness = 0)
        {
            int yLengthRaw = input.Length;
            int xLengthRaw = input[0].Length;

            int yLength = yLengthRaw + edgeThickness;
            int xLength = xLengthRaw + edgeThickness;

            char[,] map = new char[yLength, xLength];

            for(int y = 0; y < yLength; y++)
            {
                for(int x = 0; x < xLength; x++)
                {
                    if(y < edgeThickness
                        || x < edgeThickness)
                    {
                        map[y, x] = '#';
                        continue;
                    }
                    else if(y > yLengthRaw
                        || x > xLengthRaw)
                    {
                        map[y, x] = '#';
                        continue;
                    }
                    map[y, x] = input[y][x];
                }
            }
            return map;
        }
    }
}

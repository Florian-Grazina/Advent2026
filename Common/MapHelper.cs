

namespace Common
{
    public enum MapDirection
    {
        Right, Bottom, Left, Top
    }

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

            int yLength = yLengthRaw + edgeThickness * 2;
            int xLength = xLengthRaw + edgeThickness * 2;

            char[,] map = new char[yLength, xLength];

            for (int y = 0; y < yLength; y++)
            {
                for (int x = 0; x < xLength; x++)
                {
                    if (y < edgeThickness
                        || x < edgeThickness)
                    {
                        map[y, x] = '#';
                        continue;
                    }
                    else if (y > yLengthRaw
                        || x > xLengthRaw)
                    {
                        map[y, x] = '#';
                        continue;
                    }
                    map[y, x] = input[y - edgeThickness][x - edgeThickness];
                }
            }
            return map;
        }

        public static Dictionary<MapDirection, T> GetNeighbours<T>(T[,] map, Coords coords)
        {
            Dictionary<MapDirection, T> result = [];

            // Right
            result.Add(MapDirection.Right, map[coords.Y, coords.X + 1]);
            // Left
            result.Add(MapDirection.Left, map[coords.Y, coords.X - 1]);
            // Top
            result.Add(MapDirection.Top, map[coords.Y - 1, coords.X]);
            // Bot
            result.Add(MapDirection.Bottom, map[coords.Y + 1, coords.X]);

            return result;
        }

        public static IEnumerable<(T, Coords)> GoThroughMap<T>(T[,] map)
        {
            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    yield return (map[y, x], new(x, y));
                }
            }
        }
    }
}

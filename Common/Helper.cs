
namespace Common
{
    public static class Helper
    {
        public static char[,] GetMap(string[] input)
        {
            int xSize = input.First().Length;
            int ySize = input.Length;

            char[,] map = new char[xSize, ySize];

            for (int y = 0; y < ySize; y++)
            {
                for (int x = 0; x < xSize; x++)
                {
                    char c = input[y][x];
                    map[x, y] = c;
                }
            }
            return map;
        }

        public static T[,] GetMap<T>(string[] input, Func<char, T> instantiate)
        {
            int xSize = input.First().Length;
            int ySize = input.Length;

            T[,] map = new T[xSize, ySize];

            for (int y = 0; y < ySize; y++)
            {
                for (int x = 0; x < xSize; x++)
                {
                    char c = input[y][x];
                    map[x, y] = instantiate(c);
                }
            }
            return map;
        }

        public static IEnumerable<char> IterateMap(char[,] map)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    yield return map[x, y];
                }
            }
        }

        public static IEnumerable<(int, int)> FindItems(char[,] map, char toFind)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    if (map[x, y] == toFind)
                        yield return (x, y);
                }
            }
        }

        public static char[,] GetMapExtraLayer(string[] input)
        {
            int xSize = input.First().Length + 2;
            int ySize = input.Length + 2;

            char[,] map = new char[xSize, ySize];

            for (int y = 0; y < ySize; y++)
            {
                for (int x = 0; x < xSize; x++)
                {
                    if (x == 0 ||
                        x == xSize - 1 ||
                        y == 0 ||
                        y == ySize - 1)
                    {
                        map[x, y] = '.';
                        continue;
                    }

                    char c = input[y - 1][x - 1];
                    map[x, y] = c;
                }
            }

            return map;
        }

        public static void PrintMap(char[,] map)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                Console.WriteLine();
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    Console.Write(map[x, y]);
                }
            }
        }

        public static void PrintMap<T>(T[,] map)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                Console.WriteLine();
                for (int x = 0; x < map.GetLength(0); x++)
                {
                    Console.Write(map[x, y]);
                }
            }
        }

        public static IEnumerable<IEnumerable<T>> Subsets<T>(IEnumerable<T> source)
        {
            List<T> list = source.ToList();
            int length = list.Count;
            int max = (int)Math.Pow(2, list.Count);

            for (int count = 0; count < max; count++)
            {
                List<T> subset = new List<T>();
                uint rs = 0;
                while (rs < length)
                {
                    if ((count & (1u << (int)rs)) > 0)
                    {
                        subset.Add(list[(int)rs]);
                    }
                    rs++;
                }

                if (subset.Count != 0)
                    yield return subset;
            }
        }
    }
}

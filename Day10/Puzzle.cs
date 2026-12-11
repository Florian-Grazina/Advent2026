using Common;

namespace Day10
{
    public class Puzzle : DayPuzzle
    {
        private List<Tile[,]> _maps = [];

        public override object SolvePart1()
        {
            List<string> splittedInput = [];

            foreach(string line in _input)
            {
                if (string.IsNullOrEmpty(line))
                {
                    _maps.Add(MapHelper.GenerateMap(splittedInput.ToArray(), GenerateTiles));
                    splittedInput = [];
                    continue;
                }

                splittedInput.Add(line);
            }
            _maps.Add(MapHelper.GenerateMap(splittedInput.ToArray(), GenerateTiles));

            //_map = MapHelper.GenerateMap(_input, GenerateTiles);

            long result = 1;

            foreach (Tile[,] map in _maps)
                result *= GetResultFromMap(map);

            return result;
        }

        public override object SolvePart2()
        {
            return 0;
        }

        private Tile GenerateTiles(char c, Coords coords)
        {
            return c switch
            {
                '.' => new(coords, TileEnum.Empty),
                '@' => new(coords, TileEnum.Robot),
                'S' => new(coords, TileEnum.Shelter),
                '#' => new(coords, TileEnum.Wall),
                _ => throw new NotImplementedException("oops")

            };
        }

        private int GetResultFromMap(Tile[,] map)
        {
            bool expand = true;

            while (expand)
            {
                expand = false;
                foreach (Tile tile in MapHelper.GoThroughMapWith(map))
                {
                    if (tile.TileEnum == TileEnum.Robot)
                    {
                        tile.Spread(map);
                        expand = true;
                    }
                }
            }

            int result = 0;

            foreach (Tile tile in MapHelper.GoThroughMapWith(map))
            {
                if (tile.Result > 0)
                    result += tile.Result;
            }

            return result;
        }
    }
}

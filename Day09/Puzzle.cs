using Common;

namespace Day09
{
    public class Puzzle : DayPuzzle
    {
        private char[,] _map;
        private Dictionary<char, int> _printSpeed = new()
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 }
        };

        public override object SolvePart1()
        {
            _map = MapHelper.GenerateMap(_input, 1);

            bool hasChanged = true;

            while (hasChanged)
            {
                hasChanged = false;

                foreach ((char c, Coords coords) item in MapHelper.GoThroughMapWithCoords(_map))
                {
                    char c = item.c;
                    Coords coords = item.coords;

                    if (c != '.')
                        continue;

                    Dictionary<MapDirection, char> neighboursJunctions = MapHelper.GetNeighbours(_map, coords);
                    IEnumerable<MapDirection> availableJunctions = GetAvailableJunctions(neighboursJunctions);

                    if (availableJunctions.Count() == 2)
                    {
                        char junction = GetRightJunctions(availableJunctions);
                        _map[coords.Y, coords.X] = junction;
                        hasChanged = true;
                    }
                }
            }

            long result = GetPrintTimeBoard();
            return result;
        }

        public override object SolvePart2()
        {
            return 0;
        }

        private IEnumerable<MapDirection> GetAvailableJunctions(Dictionary<MapDirection, char> neighbourJunctions)
        {
            Dictionary<MapDirection, char> dico = [];

            // Right
            if (neighbourJunctions.TryGetValue(MapDirection.Right, out char value))
            {
                if (value is '7' or 'J' or '-' or '.')
                    dico.Add(MapDirection.Right, value);
            }

            // Left
            if (neighbourJunctions.TryGetValue(MapDirection.Left, out value))
            {
                if (value is 'F' or 'L' or '-' or '.')
                    dico.Add(MapDirection.Left, value);
            }

            // Top
            if (neighbourJunctions.TryGetValue(MapDirection.Bottom, out value))
            {
                if (value is 'J' or 'L' or '|' or '.')
                    dico.Add(MapDirection.Bottom, value);
            }

            // Bottom
            if (neighbourJunctions.TryGetValue(MapDirection.Top, out value))
            {
                if (value is '7' or 'F' or '|' or '.')
                    dico.Add(MapDirection.Top, value);
            }

            IEnumerable<MapDirection> pureJunctions = dico.Where(x => x.Value != '.').Select(x => x.Key);
            if (pureJunctions.Count() == 2)
                return pureJunctions;

            return dico.Keys;
        }

        private char GetRightJunctions(IEnumerable<MapDirection> availableJunctions)
        {
            if (availableJunctions.All(x => x == MapDirection.Left || x == MapDirection.Right))
                return '-';

            if (availableJunctions.All(x => x == MapDirection.Top || x == MapDirection.Bottom))
                return '|';

            if (availableJunctions.All(x => x == MapDirection.Right || x == MapDirection.Bottom))
                return 'F';

            if (availableJunctions.All(x => x == MapDirection.Left || x == MapDirection.Bottom))
                return '7';

            if (availableJunctions.All(x => x == MapDirection.Right || x == MapDirection.Top))
                return 'L';

            if (availableJunctions.All(x => x == MapDirection.Top || x == MapDirection.Left))
                return 'J';

            throw new Exception("oh no");
        }

        private long GetPrintTimeBoard()
        {
            long result = 0;

            foreach ((char c, Coords coords) item in MapHelper.GoThroughMapWithCoords(_map))
            {
                char c = item.c;
                Coords coords = item.coords;

                if (!_printSpeed.TryGetValue(c, out int printSpeed))
                    continue;

                int positionFactor = GetPositionFactor(coords);

                result += printSpeed * positionFactor;
            }
            return result;
        }

        private int GetPositionFactor(Coords coords)
        {
            return 1 + (coords.X - 1) * 1000 + (coords.Y - 1);
        }
    }
}

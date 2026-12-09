using Common;

namespace Day09
{
    public class Puzzle : DayPuzzle
    {
        private char[,] _map;

        public override object SolvePart1()
        {
            _map = MapHelper.GenerateMap(_input, 1);
            MapHelper.PrintMap(_map);
            throw new NotImplementedException();
        }

        public override object SolvePart2()
        {
            throw new NotImplementedException();
        }
    }
}

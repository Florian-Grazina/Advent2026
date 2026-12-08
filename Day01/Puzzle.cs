using Common;

namespace Day01
{
    public class Puzzle : DayPuzzle
    {
        public override object SolvePart1()
        {
            var top3MostCommon = _input.GroupBy(x => x)
                            .OrderByDescending(x => x.Count())
                            .Take(3)
                            .Select(x => int.Parse(x.Key));

            return GetResult(top3MostCommon);
        }

        public override object SolvePart2()
        {
            var top3LeastCommon = _input.GroupBy(x => x)
                            .OrderBy(x => x.Count())
                            .Take(3)
                            .Select(x => int.Parse(x.Key));

            return GetResult(top3LeastCommon);
        }

        private long GetResult(IEnumerable<int> enumeration)
        {
            long result = 1;

            foreach (int data in enumeration)
                result *= data;

            return result;
        }
    }
}

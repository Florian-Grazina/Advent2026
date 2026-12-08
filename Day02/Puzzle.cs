using Common;

namespace Day02
{
    public class Puzzle : DayPuzzle
    {
        private readonly char[] waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
        private readonly char[] waypointsP2 = ['r', 'v', 'b', 'g', 'y', 'o'];
        private int waypointsIndex = 1;

        public override object SolvePart1()
        {

            return Solve(_input[0]);
        }

        public override object SolvePart2()
        {
            long result = 0;

            List<IGrouping<char, char>> group = _input[0]
                .ToCharArray()
                .GroupBy(x => x)
                .ToList();

            string newProgram = "";

            foreach (char waypoint in waypointsP2)
            {
                var waypointsCount = group.FirstOrDefault(x => x.Key == waypoint)?.Count() ?? 0;

                newProgram += new string(waypoint, waypointsCount);
            }

            return Solve(newProgram);

            foreach (char waypoint in waypointsP2)
            {
                result++;

                var waypointsCount = group.FirstOrDefault(x => x.Key == waypoint)?.Count() ?? 0;
                result += (waypointsCount * 5);
            }

            return result;
        }

        private long Solve(string input)
        {
            waypointsIndex = 1;

            Queue<char> queue = new(input.ToCharArray());
            long result = 0;

            while (queue.Count > 0)
            {
                char waypoint = queue.Dequeue();
                char nextWaypoint;

                do
                {
                    nextWaypoint = GetNextWaypoint();
                    result++;
                }
                while (nextWaypoint != waypoint);
            }

            return result;
        }

        private char GetNextWaypoint()
        {
            char nextWaypoint = waypoints[waypointsIndex];

            waypointsIndex++;
            waypointsIndex %= 6;

            return nextWaypoint;
        }
    }
}

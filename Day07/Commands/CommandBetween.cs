
using Common;

namespace Day07.Commands
{
    internal class CommandBetween : CommandBase
    {
        private string _pointId1;
        private string _pointId2;

        public CommandBetween(string targetPointId, string pointId1, string pointId2) : base(targetPointId)
        {
            _pointId1 = pointId1;
            _pointId2 = pointId2;
        }

        public override bool CanExecute(Dictionary<string, Point> points)
        {
            int numberOfKnownPoints = 0;
            numberOfKnownPoints += points.ContainsKey(TargetPoint) ? 1 : 0;
            numberOfKnownPoints += points.ContainsKey(_pointId1) ? 1 : 0;
            numberOfKnownPoints += points.ContainsKey(_pointId2) ? 1 : 0;

            return numberOfKnownPoints >= 2;
        }

        public override Point Execute(Dictionary<string, Point> points)
        {
            if (!points.ContainsKey(TargetPoint))
                return FindTargetPoint(points);

            else
                return FindPointsBasedOnTarger(points);
        }

        private Point FindTargetPoint(Dictionary<string, Point> points)
        {
            Coords point1 = points[_pointId1].Coords;
            Coords point2 = points[_pointId2].Coords;

            Coords newCoords = new((point1.X + point2.X) / 2, (point1.Y + point2.Y) / 2);
            return new(TargetPoint, newCoords);
        }

        private Point FindPointsBasedOnTarger(Dictionary<string, Point> points)
        {
            Point targetPoint = points[TargetPoint];
            if (!points.TryGetValue(_pointId1, out Point? knownPoint))
                knownPoint = points[_pointId2];

            Coords newCoords = new(
                targetPoint.X * 2 - knownPoint.X,
                targetPoint.Y * 2 - knownPoint.Y);

            return new Point(targetPoint.Id, newCoords);
        }
    }
}

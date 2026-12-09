using Common;

namespace Day07.Commands
{
    // A is between B and C
    internal class CommandBetween : CommandBase
    {
        private string _originalPointId;
        private string _pointId1;
        private string _pointId2;

        public CommandBetween(string originalPointId, string pointId1, string pointId2)
        {
            _originalPointId = originalPointId;
            _pointId1 = pointId1;
            _pointId2 = pointId2;
        }

        public override bool CanExecute(Dictionary<string, Point> points)
        {
            int numberOfKnownPoints = 0;
            numberOfKnownPoints += points.ContainsKey(_originalPointId) ? 1 : 0;
            numberOfKnownPoints += points.ContainsKey(_pointId1) ? 1 : 0;
            numberOfKnownPoints += points.ContainsKey(_pointId2) ? 1 : 0;

            return numberOfKnownPoints >= 2;
        }

        public override Point Execute(Dictionary<string, Point> points)
        {
            if (!points.ContainsKey(_originalPointId))
                return FindOriginalPointId(points); 

            else
                return FindPointsBasedOnTarger(points);
        }

        private Point FindOriginalPointId(Dictionary<string, Point> points)
        {
            Coords point1 = points[_pointId1].Coords;
            Coords point2 = points[_pointId2].Coords;

            Coords newCoords = new((point1.X + point2.X) / 2, (point1.Y + point2.Y) / 2);
            return new(_originalPointId, newCoords);
        }

        private Point FindPointsBasedOnTarger(Dictionary<string, Point> points)
        {
            Point targetPoint = points[_originalPointId];
            if (!points.TryGetValue(_pointId1, out Point? knownPoint))
                knownPoint = points[_pointId2];

            Coords newCoords = new(
                targetPoint.X * 2 - knownPoint.X,
                targetPoint.Y * 2 - knownPoint.Y);

            return new Point(targetPoint.Id, newCoords);
        }
    }
}

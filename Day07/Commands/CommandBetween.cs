
using Common;

namespace Day07.Commands
{
    internal class CommandBetween : CommandBase
    {
        private string _pointId1;
        private string _pointId2;

        public CommandBetween(string newPointId, string pointId1, string pointId2) : base(newPointId)
        {
            _pointId1 = pointId1;
            _pointId2 = pointId2;
        }

        public override bool CanExecute(Dictionary<string, Point> points)
        {
            return points.ContainsKey(_pointId1)
                && points.ContainsKey(_pointId2);
        }

        public override Point Execute(Dictionary<string, Point> points)
        {
            Coords point1 = points[_pointId1].Coords;
            Coords point2 = points[_pointId2].Coords;

            Coords newCoords = new((point1.X + point2.X) / 2, (point1.Y + point2.Y) / 2);
            return new(NewPointId, newCoords);
        }
    }
}

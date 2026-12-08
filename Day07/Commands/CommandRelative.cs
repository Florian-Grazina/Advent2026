using Common;

namespace Day07.Commands
{
    internal class CommandRelative : CommandBase
    {
        private string _originalPointId;
        private Coords _offsetCoords;

        public CommandRelative(string newPointId, string pointId, Coords offsetCoords) : base (newPointId)
        {
            _offsetCoords = offsetCoords;
            _originalPointId = pointId;
        }

        public override bool CanExecute(Dictionary<string, Point> points)
        {
            return points.ContainsKey(_originalPointId);
        }

        public override Point Execute(Dictionary<string, Point> points)
        {
            Point originalPoint = points[_originalPointId];
            Coords originalCoords = originalPoint.Coords;

            Coords newCoords = new(originalCoords.X + _offsetCoords.X, originalCoords.Y + _offsetCoords.Y);
            return new(NewPointId, newCoords);
        }
    }
}

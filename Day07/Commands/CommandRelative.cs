using Common;

namespace Day07.Commands
{
    internal class CommandRelative : CommandBase
    {
        private string _isPointId;
        private string _fromPointId;
        private Coords _offsetCoords;

        public CommandRelative(string isPointId, string fromPointId, Coords offsetCoords)
        {
            _offsetCoords = offsetCoords;
            _isPointId = isPointId;
            _fromPointId = fromPointId;
        }

        public override bool CanExecute(Dictionary<string, Point> points)
        {
            return points.ContainsKey(_fromPointId) 
                || points.ContainsKey(_isPointId);
        }

        public override Point Execute(Dictionary<string, Point> points)
        {
            Point originalPoint = points[_fromPointId];
            Coords originalCoords = originalPoint.Coords;

            Coords newCoords = new(originalCoords.X + _offsetCoords.X, originalCoords.Y + _offsetCoords.Y);
            return new(TargetPoint, newCoords);
        }
    }
}

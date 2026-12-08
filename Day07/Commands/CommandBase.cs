namespace Day07.Commands
{
    internal abstract class CommandBase
    {
        public string NewPointId { get; }

        protected CommandBase(string targetPointId)
        {
            NewPointId = targetPointId;
        }

        public abstract Point Execute(Dictionary<string, Point> points);
        public abstract bool CanExecute(Dictionary<string, Point> points);
    }
}

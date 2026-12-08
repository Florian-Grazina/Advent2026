namespace Day07.Commands
{
    internal abstract class CommandBase
    {
        public abstract Point Execute(Dictionary<string, Point> points);
        public abstract bool CanExecute(Dictionary<string, Point> points);
    }
}

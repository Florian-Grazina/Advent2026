using Common;
using Day07.Commands;

namespace Day07
{
    public class Puzzle : DayPuzzle
    {
        private Queue<CommandBase> _commands = [];
        private Dictionary<string, Point> _points = [];

        private int _maxX = 0;
        private int _maxY = 0;

        public override object SolvePart1()
        {
            foreach (string line in _input)
            {
                if (line.Contains("at"))
                {
                    // A is at 10606,13707
                    string[] data = line.Split(" is at ");
                    string[] coordsString = data.Last().Split(",");

                    Point point = new(
                        data[0],
                        new(int.Parse(coordsString[0]), int.Parse(coordsString[1])));

                    UpdateMax(point);

                    _points.Add(data[0], point);
                }
                else if (line.Contains("from"))
                {
                    // B is +17,-161 from A
                    string[] data = line.Split(" is ");
                    string[] data2 = data.Last().Split(" from ");
                    string[] offsetCoords = data2[0].Split(',');

                    CommandBase command = new CommandRelative(
                        data[0], data2.Last(),
                        new(int.Parse(offsetCoords[0]), int.Parse(offsetCoords[1])));

                    _commands.Enqueue(command);
                }
                else
                {
                    // D is between E and B
                    string[] data = line.Split(" is between ");
                    string[] data2 = data.Last().Split(" and ");

                    CommandBase command = new CommandBetween(data[0], data2[0], data2[1]);

                    _commands.Enqueue(command);
                }
            }

            while (_commands.Count > 0 && !_points.ContainsKey("SHOVEL"))
            {
                CommandBase cmd = _commands.Dequeue();
                if (cmd.CanExecute(_points))
                {
                    Point point = cmd.Execute(_points);
                    _points.Add(cmd.NewPointId, point);

                    UpdateMax(point);
                }
                else
                    _commands.Enqueue(cmd);
            }

            return $"{_points["SHOVEL"].X},{_points["SHOVEL"].Y}";
        }

        public override object SolvePart2()
        {
           

            //char[,] map = new char[_maxX + 2, _maxY + 2];

            //for (int y = 0; y < _maxY; y++)
            //{
            //    for (int x = 0; x < _maxX; x++)
            //    {
            //        map[x, y] = '.';
            //    }
            //}

            //foreach (Point point in _points.Values)
            //{
            //    map[point.X, point.Y] = '#';
            //}

            //foreach(Point point in _points.Values)
            //{
            //    char topLeft = map[point.X - 1, point.Y - 1];
            //    char topRight = map[point.X + 1, point.Y - 1];
            //    char botLeft = map[point.X - 1, point.Y + 1];
            //    char botRight = map[point.X + 1, point.Y + 1];

            //    if(topLeft == '#' &&
            //        topRight == '#' &&
            //        botLeft == '#' &&
            //        botRight == '#')
            //        Console.WriteLine();
            //}
            return 0;
        }

        private void UpdateMax(Point point)
        {
            if(_maxX < point.X)
                _maxX = point.X;

            if(_maxY < point.Y)
                _maxY = point.Y;
        }
    }
}

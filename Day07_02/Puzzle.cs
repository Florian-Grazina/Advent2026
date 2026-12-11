using Common;

namespace Day07_02
{
    public class Puzzle : DayPuzzle
    {
        private Dictionary<string, Coords> _points = [];
        private List<Calcul> _calculs = [];

        public override object SolvePart1()
        {
            SetPuzzle();

            while (_calculs.Count > 0 && !_points.ContainsKey("SHOVEL"))
            {
                CalculGenerator.UpdatePoints(_calculs, _points);
                foreach(Calcul calcul in _calculs.Where(c => c.MissingCoords.Count <= 1))
                {
                    //KeyValuePair<string, Coords> newCoords = CalculSolver.CalculatePoint(calcul);
                    _calculs.Remove(calcul);
                }
            }

            return 0;
        }

        public override object SolvePart2()
        {
            return new object();
        }

        private void SetPuzzle()
        {
            _points = [];
            _calculs = [];

            foreach (string line in _input)
            {
                if (line.Contains("at"))
                {
                    // A is at 10606,13707
                    string[] data = line.Split(" is at ");
                    string[] coordsString = data.Last().Split(",");

                    Coords coords = new(int.Parse(coordsString[0]), int.Parse(coordsString[1]));
                    _points.Add(data[0], coords);
                }
                else if (line.Contains("from"))
                {
                    Calcul newCalcul = CalculGenerator.GenerateIsFromCalcul(line);
                    //_calculs.Enqueue(newCalcul);
                }
                else
                {
                    Calcul newCalcul = CalculGenerator.GenerateBetweenCalcul(line);
                    //_calculs.Enqueue(newCalcul);
                }
            }
        }
    }
}


namespace Day03
{
    internal class Coords
    {
        public Coords((int, int) pointA, (int, int) pointB, (int, int) pointC, (int, int) pointD)
        {
            PointB = pointB;
            PointC = pointC;
            PointD = pointD;
            PointA = pointA;
        }

        public (int, int) PointA { get; set; }
        public (int, int) PointB { get; set; }
        public (int, int) PointC { get; set; }
        public (int, int) PointD { get; set; }

        public List<(int, int)> GetTuppleOfEachPoints(int x, int y)
        {
            List<(int, int)> result = [];

            result.Add(new(PointA.Item1 + y, PointA.Item2 + x));
            result.Add(new(PointB.Item1 + y, PointB.Item2 + x));
            result.Add(new(PointC.Item1 + y, PointC.Item2 + x));
            result.Add(new(PointD.Item1 + y, PointD.Item2 + x));

            return result;
        }
    }
}

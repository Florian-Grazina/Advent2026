using Common;

namespace Day07
{
    internal class Point
    {
        public Point(string id, Coords coords)
        {
            Id = id;
            Coords = coords;
        }

        public string Id { get; set; }
        public Coords Coords { get; set; }
        public int X => Coords.X;
        public int Y => Coords.Y;
    }
}

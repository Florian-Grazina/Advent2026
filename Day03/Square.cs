using System.ComponentModel.DataAnnotations;

namespace Day03
{
    internal class Square
    {
        public int X { get; set; }
        public int Y { get; set; }

        public int MaxX => X;
        public int MaxY => X + Y;
        public int MinX => -Y;
        public int MinY => 0;

        public int Result { get; set; } = 0;

        public Square(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Coords Get4Points()
        {
            (int, int) pointA = (0, 0);
            (int, int) pointB = (Y, X);
            (int, int) pointC = (Y + X, X - Y);
            (int, int) pointD = (X, -Y);

            return new Coords(pointA, pointB, pointC, pointD);
        }

    }
}

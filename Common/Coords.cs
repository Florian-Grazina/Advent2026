namespace Common
{
    public class Coords
    {
        public Coords(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Coords(string x, string y)
        {
            X = int.Parse(x);
            Y = int.Parse(y);
        }

        public int X { get; set; }
        public int Y { get; set; }

        public override string ToString()
        {
            return $"X: {X} / Y: {Y}";
        }
    }
}

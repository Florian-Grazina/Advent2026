namespace Common
{
    public class Coords(int x, int y)
    {
        public int X { get; set; } = x;
        public int Y { get; set; } = y;

        public override string ToString()
        {
            return $"X: {X}\nY: {Y}";
        }
    }
}

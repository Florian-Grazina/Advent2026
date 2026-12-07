using Common;

namespace Day06
{
    internal static class CoordsSetter
    {
        private static RotationState state;

        public static void Rotate()
        {
            int nextRotationId = ((int)state + 1) % 4;
            state = (RotationState)nextRotationId;
        }

        public static Coords CreateNextCoord(Coords coord)
        {
            return state switch
            {
                RotationState.Right => new Coords(coord.X + 1, coord.Y),
                RotationState.Down => new Coords(coord.X, coord.Y + 1),
                RotationState.Left => new Coords(coord.X - 1, coord.Y),
                RotationState.Up => new Coords(coord.X, coord.Y - 1),
                _ => throw new Exception()
            };
        }

        private enum RotationState
        {
            Right,
            Down,
            Left,
            Up
        }
    }
}

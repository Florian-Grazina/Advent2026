using Common;

namespace Day03
{
    public class Puzzle : DayPuzzle
    {
        // 1277 too low
        private int MaxGrid => _input.Length - 1;

        public override object SolvePart1()
        {
            int result = 0;

            for (int y = 0; y < _input.Length; y++)
            {
                for (int x = 0; x < _input[0].Length; x++)
                {
                    if (_input[y][x] == '#')
                    {
                        result += TryFindSquares(x, y);
                    }
                }
            }

            return result;
        }

        private int TryFindSquares(int startX, int startY)
        {
            int step = 1;
            int nbOfSquare = 0;

            do
            {
                if (startX + step > MaxGrid
                    || startY + step > MaxGrid)
                    break;

                if (_input[startY][startX + step] == '#'
                    && _input[startY + step][startX] == '#'
                    && _input[startY + step][startX + step] == '#')
                {
                    nbOfSquare++;
                }
                step++;
            } while (startX + step < _input[0].Length);

            return nbOfSquare;
        }

        public override object SolvePart2()
        {
            int squareStep = 1;
            int result = 0;

            while (squareStep < 150)
            {
                List<Square> squaresToTest = CreateSquaresByNumberOfSteps(squareStep);

                Parallel.ForEach(squaresToTest, TestSquareOnInput);

                //foreach (Square square in squaresToTest)
                //    TestSquareOnInput(square);

                result += squaresToTest.Sum(s => s.Result);
                squareStep++;
            }

            return result;
        }

        private void TestSquareOnInput(Square squareToTest)
        {
            Coords coords = squareToTest.Get4Points();

            for (int y = 0; y < _input.Length; y++)
            {
                for (int x = 0; x < _input[0].Length; x++)
                {
                    if (TestCoordsOnInput(coords, x, y))
                        squareToTest.Result++;
                }
            }
        }

        private bool TestCoordsOnInput(Coords coords, int x, int y)
        {
            var ok = coords.GetTuppleOfEachPoints(x, y);

            foreach ((int, int) coord in ok)
            {
                if (coord.Item1 > MaxGrid
                    || coord.Item2 > MaxGrid
                    || coord.Item1 < 0
                    || coord.Item2 < 0)
                    return false;

                if (_input[coord.Item1][coord.Item2] == '#')
                    continue;
                else
                    return false;
            }
            return true;
        }

        private List<Square> CreateSquaresByNumberOfSteps(int numberOfSteps)
        {
            List<Square> result = [];

            for (int i = numberOfSteps; i > 0; i--)
                result.Add(new(i, numberOfSteps - i));

            return result;
        }
    }
}

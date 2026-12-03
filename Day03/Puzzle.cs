using Common;
using System.Reflection.Metadata.Ecma335;

namespace Day03
{
    public class Puzzle : DayPuzzle
    {
        private Dictionary<int, List<int>> treesPosition = []; // col index / trees y position

        public override long SolvePart1()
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

        public override long SolvePart2()
        {
            FillDico();
            int result = 0;

            for (int y = 0; y < _input.Length; y++)
            {
                for (int x = y + 1; x < _input.Length; x++)
                    result += GetNumberOfRectangle(treesPosition[y], treesPosition[x]);
            }

            return result;
        }

        private void FillDico()
        {
            int nbOfCol = _input[0].Length;
            for (int col = 0; col < nbOfCol; col++)
                treesPosition[col] = new List<int>();

            for (int y = 0; y < _input.Length; y++)
            {
                for (int x = 0; x < _input[y].Length; x++)
                {
                    if (_input[y][x] == '#')
                        treesPosition[x].Add(y);
                }
            }
        }

        private int GetResultByNbOfInteresction(int nbOfInteresction)
        {
            int result = 0;

            for (int i = 1; i <= nbOfInteresction; i++)
                result += i - 1;

            return result;
        }

        private int GetNumberOfRectangle(List<int> list1, List<int> list2)
        {
            int numberOfInteresction = list1.Intersect(list2).Count();
            return GetResultByNbOfInteresction(numberOfInteresction);
        }

        private int TryFindSquares(int startX, int startY)
        {
            int step = 1;
            int nbOfSquare = 0;

            do
            {
                try
                {
                    if (_input[startY][startX + step] == '#'
                        && _input[startY + step][startX] == '#'
                        && _input[startY + step][startX + step] == '#')
                    {
                        nbOfSquare ++;
                    }
                }
                catch
                {

                }
                step++;
            } while (startX + step < _input[0].Length);

            return nbOfSquare;
        }
    }
}

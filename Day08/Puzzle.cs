using Common;
using System.Buffers;

namespace Day08
{
    public class Puzzle : DayPuzzle
    {
        private string _seed = "";
        private int _passwordStart;
        private int _passwordLength;
        private int _step = 0;

        public override object SolvePart1()
        {
            ParseInput();

            long lengthRequiered = _passwordLength + _passwordStart;

            while (_seed.Length < lengthRequiered)
                RunStep();

            string password = _seed.Substring(_passwordStart - 1, _passwordLength);

            return password;
        }

        public override object SolvePart2()
        {
            ParseInput();
            return 0;
        }

        private void ParseInput()
        {
            _seed = _input[0].Split(": ").Last();
            _passwordStart = int.Parse(_input[1].Split(": ").Last());
            _passwordLength = int.Parse(_input[2].Split(": ").Last());
        }

        private void RunStep()
        {
            _step++;

            char[] lettersPicked = _seed.Substring(_step - 1, _step).ToCharArray();
            string lettersToAdd = "";

            for (int i = lettersPicked.Length - 1; i >= 0; i--)
                lettersToAdd += lettersPicked[i];

            _seed += lettersToAdd;
        }
    }
}

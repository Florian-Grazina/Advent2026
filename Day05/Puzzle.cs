using Common;
using Day05.Buttons;

namespace Day05
{
    public class Puzzle : DayPuzzle
    {
        private HashSet<string> _result = [];
        private HashSet<string> _oldResult = [];

        private List<ButtonBase> _buttons = [];

        public override object SolvePart1()
        {
            _buttons = _input[0]
                .Split(" ")
                .Select(ButtonBuilder.Build)
                .ToList();

            PressButtonsRecurse("0", null, 0);

            return _result.Sum(int.Parse);
        }

        public override object SolvePart2()
        {
            _result = [];
            _buttons = _input[0]
                .Split(" ")
                .Select(ButtonBuilder.Build)
                .ToList();

            PressButtonsPart2();

            return _result.Sum(int.Parse);
        }

        private void PressButtonsRecurse(string display, ButtonBase? buttonToPress, int numberOfPress)
        {
            if (buttonToPress != null)
            {
                display = buttonToPress.Press(display);
                numberOfPress++;
            }

            _result.Add(display);

            if (numberOfPress >= 3)
                return;

            else
            {
                foreach (ButtonBase button in _buttons)
                {
                    PressButtonsRecurse(display, button, numberOfPress);
                }
            }
        }

        private void PressButtonsPart2()
        {
            _result.Add("0");
            while (_oldResult.Count != _result.Count)
            {
                _oldResult = _result.ToHashSet();

                foreach (ButtonBase button in _buttons)
                {
                    foreach (string res in _oldResult)
                    {
                        string ok = button.Press(res);

                        if (ok.Length <= 4)
                            _result.Add(ok);
                    }
                }
            }
        }
    }
}

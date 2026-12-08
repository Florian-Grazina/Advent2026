namespace Day05.Buttons
{
    internal class Append : ButtonBase
    {
        private string _input;

        public Append(string buttonInput)
        {
            _input = buttonInput;
        }

        public override string Press(string display)
        {
            if (display == "0")
                display = _input;
            else
                display += _input;

            return display;
        }
        internal override void Test()
        {
            string display = "0";

            Press(display);
            Press(display);
        }
    }
}

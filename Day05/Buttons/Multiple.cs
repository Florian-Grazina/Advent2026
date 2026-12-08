namespace Day05.Buttons
{
    internal class Multiple : ButtonBase
    {
        private int _input;

        public Multiple(string buttonInput)
        {
            _input = int.Parse(buttonInput[^1].ToString());
        }

        public override string Press(string display)
        {
            int number = int.Parse(display);
            number *= _input;
            return number.ToString();
        }

        internal override void Test()
        {
            string display = "0";

            display = "11";
        }
    }
}

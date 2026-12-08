namespace Day05.Buttons
{
    internal class Divide : ButtonBase
    {
        private int _input;

        public Divide(string buttonInput)
        {
            _input = int.Parse(buttonInput[^1].ToString());
        }

        public override string Press(string display)
        {
            int number = int.Parse(display);
            number /= _input;
            return number.ToString();
        }

        internal override void Test()
        {
            string display = "118";
        }
    }
}

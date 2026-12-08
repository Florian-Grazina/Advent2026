namespace Day05.Buttons
{
    internal class Bksp : ButtonBase
    {
        public override string Press(string display)
        {
            if (display.Length == 1)
                return "0";

            else
                return display.Substring(0, display.Length - 1);
        }
        internal override void Test()
        {
            string display = "26";

        }
    }
}

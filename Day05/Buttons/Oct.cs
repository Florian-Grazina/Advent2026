namespace Day05.Buttons
{
    internal class Oct : ButtonBase
    {
        public override string Press(string display)
        {
            return Convert.ToString(int.Parse(display), 8);
        }

        internal override void Test()
        {
            string display = "123";

        }
    }
}

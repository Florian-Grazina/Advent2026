namespace Day05.Buttons
{
    internal class Change : ButtonBase
    {
        private char _inputToDelete;
        private char _inputToAdd;

        public Change(string buttonInput)
        {
            _inputToDelete = buttonInput[0];
            _inputToAdd = buttonInput[^1];
        }

        public override string Press(string display)
        {
            return display.Replace(_inputToDelete, _inputToAdd);
        }

        internal override void Test()
        {
            string display = "101";
        }
    }
}

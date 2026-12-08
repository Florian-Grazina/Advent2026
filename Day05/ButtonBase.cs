namespace Day05
{
    internal abstract class ButtonBase
    {
        public abstract string Press(string display);

        internal abstract void Test();
    }

    internal enum ButtonType
    {
        Append,
        Multiple,
        Divide,
        Oct,
        Bksd,
        Change
    }
}

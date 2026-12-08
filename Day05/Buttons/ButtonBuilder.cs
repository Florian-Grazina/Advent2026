namespace Day05.Buttons
{
    static internal class ButtonBuilder
    {
        internal static ButtonBase Build(string input)
        {
            input = input.Replace("[", "")
                .Replace("]", "");

            if(int.TryParse(input, out _))
                return new Append(input);

            if (input == "bksp")
                return new Bksp();

            if (input == "oct")
                return new Oct();

            if (input.StartsWith('*'))
                return new Multiple(input);

            if (input.StartsWith('/'))
                return new Divide(input);

            return new Change(input);
        }
    }
}

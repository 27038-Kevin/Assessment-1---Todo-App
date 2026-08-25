namespace TodoApp.Utils
{
    public class InputValidator
    {
        public static string Sanitize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            return input.Trim();
        }

        public static bool IsValidMenuChoice(int lower, int upper, string choice, out int parsedValue)
        {
            return int.TryParse(choice, out parsedValue)
                && parsedValue >= lower
                && parsedValue <= upper;
        }
    }
}

using System.Text;

namespace KeypadTextProcessor
{
    public static class OldPhonePad
    {
        private static readonly Dictionary<char, string> KeypadMapping = new()
        {
            { '0', " " },
            { '1', "&'(" },
            { '2', "ABC" },
            { '3', "DEF" },
            { '4', "GHI" },
            { '5', "JKL" },
            { '6', "MNO" },
            { '7', "PQRS" },
            { '8', "TUV" },
            { '9', "WXYZ" }
        };

        public static string ProcessInput(string input)
        {
            if (string.IsNullOrEmpty(input) || input == "#")
                return string.Empty;

            var result = new StringBuilder();
            
            var normalizedInput = NormalizeInput(input);
            var tokens = ParseInput(normalizedInput);

            foreach (var token in tokens)
            {
                if (token == "*")
                {
                    // Backspace - remove last character
                    if (result.Length > 0)
                        result.Length--;
                }
                else if (token == "#")
                {
                    // Send - end processing
                    break;
                }
                else if (IsValidKeySequence(token))
                {
                    char letter = ConvertKeySequenceToLetter(token);
                    if (letter != '\0')
                        result.Append(letter);
                }
            }

            return result.ToString();
        }

        private static string NormalizeInput(string input)
        {
            bool IsKey(char ch) => char.IsDigit(ch);

            var result = new StringBuilder();
            char? last = null;

            foreach (char current in input)
            {
                // Insert a space when switching from one digit to a different digit
                if (last.HasValue &&
                    last != current &&
                    IsKey(current) &&
                    IsKey(last.Value))
                {
                    result.Append(' ');
                }

                result.Append(current);
                last = current;
            }

            return result.ToString();
        }

        private static List<string> ParseInput(string input)
        {
            var tokens = new List<string>();
            var currentToken = new StringBuilder();

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (c == ' ')
                {
                    // Space separates tokens
                    if (currentToken.Length > 0)
                    {
                        tokens.Add(currentToken.ToString());
                        currentToken.Clear();
                    }
                }
                else if (c == '*' || c == '#')
                {
                    // Special characters are their own tokens
                    if (currentToken.Length > 0)
                    {
                        tokens.Add(currentToken.ToString());
                        currentToken.Clear();
                    }
                    tokens.Add(c.ToString());
                }
                else
                {
                    currentToken.Append(c);
                }
            }

            // Add the last token if any
            if (currentToken.Length > 0)
            {
                tokens.Add(currentToken.ToString());
            }

            return tokens;
        }

        private static bool IsValidKeySequence(string token)
        {
            if (string.IsNullOrEmpty(token))
                return false;

            // Check if all characters in the token are the same and it's a valid keypad key
            char firstChar = token[0];
            if (!KeypadMapping.ContainsKey(firstChar))
                return false;

            return token.All(c => c == firstChar);
        }

        private static char ConvertKeySequenceToLetter(string keySequence)
        {
            if (string.IsNullOrEmpty(keySequence))
                return '\0';

            char key = keySequence[0];
            int pressCount = keySequence.Length;

            if (!KeypadMapping.ContainsKey(key))
                return '\0';

            string letters = KeypadMapping[key];
            
            // Press count should be within the range of available letters
            if (pressCount < 1)
                return '\0';

            return letters[(pressCount - 1) % letters.Length];
        }
    }
}

using System.Text;

namespace KeypadTextProcessor.Core;

public class DefaultTokenizer : IInputTokenizer
{
    public IEnumerable<string> Tokenize(string input)
    {
        string normalizedInput = NormalizeInput(input);
        return ParseInput(normalizedInput);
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
}
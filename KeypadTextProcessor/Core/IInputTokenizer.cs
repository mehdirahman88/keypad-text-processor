namespace KeypadTextProcessor.Core;

public interface IInputTokenizer
{
    IEnumerable<string> Tokenize(string input);
}
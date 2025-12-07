namespace KeypadTextProcessor.Core;

public interface IKeypadProcessor
{
    string Process(IEnumerable<string> tokens);
}
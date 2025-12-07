using System.Text;

namespace KeypadTextProcessor.Core
{
    public static class OldPhonePad
    {
        private static readonly IKeypadProcessor Processor = new MultiTapProcessor();
        private static readonly IInputTokenizer Tokenizer = new DefaultTokenizer();

        public static string ProcessInput(string input)
        {
            if (string.IsNullOrEmpty(input) || input == "#")
                return string.Empty;
            
            var tokens = Tokenizer.Tokenize(input);
            return Processor.Process(tokens);
        }
    }
}

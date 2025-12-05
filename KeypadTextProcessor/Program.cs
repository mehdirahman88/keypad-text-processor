using KeypadTextProcessor;

// Example usage of the OldPhonePad class
Console.WriteLine("Old Phone Keypad Text Processor");
Console.WriteLine("================================");
Console.WriteLine();

// Test cases demonstrating functionality
var testCases = new[]
{
    ("2#", "Single letter A"),
    ("22#", "Single letter B"),
    ("222#", "Single letter C"),
    ("222 2 22#", "Example from problem: CAB"),
    ("44 33 555 555 666#", "HELLO"),
    ("9 666 777 555 3#", "WORLD"),
    ("44 33 555 555 666 * * 9 666 777 555 3#", "HELLO -> backspace twice -> WORLD"),
    ("2 22 222 3 33 333#", "ABCDEF"),
    ("7777 88 33 7777 8#", "QUEST"),
    ("*#", "Backspace on empty"),
    ("#", "Empty input")
};

foreach (var (input, description) in testCases)
{
    string result = OldPhonePad.ProcessInput(input);
    Console.WriteLine($"Input: \"{input}\"");
    Console.WriteLine($"Description: {description}");
    Console.WriteLine($"Output: \"{result}\"");
    Console.WriteLine();
}

Console.WriteLine("Interactive mode - Enter your keypad input (end with #):");
Console.WriteLine("Keys: 0(space), 1(puncutation), 2(ABC) 3(DEF) 4(GHI) 5(JKL) 6(MNO) 7(PQRS) 8(TUV) 9(WXYZ)");
Console.WriteLine("Special: * (backspace), # (send), space (pause)");
Console.WriteLine("Type 'quit' to exit");
Console.WriteLine();

while (true)
{
    Console.Write("Enter input: ");
    string? userInput = Console.ReadLine();
    
    if (string.IsNullOrEmpty(userInput) || userInput.ToLower() == "quit")
        break;
    
    if (!userInput.Contains('#'))
        userInput += "#";
    
    string output = OldPhonePad.ProcessInput(userInput);
    Console.WriteLine($"Result: \"{output}\"");
    Console.WriteLine();
}

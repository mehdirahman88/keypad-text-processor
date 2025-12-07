# Old Phone Keypad Text Processor

A C# implementation of an old phone keypad text processor that converts numeric keypad input into text, following Test-Driven Development (TDD) principles and GitHub workflows.

## Problem Description

This project simulates an old phone keypad where:
- Each number key (2-9) represents multiple letters
- Pressing a key multiple times cycles through its letters
- A space acts as a pause to separate characters from the same key
- `*` acts as backspace to remove the last character
- `#` acts as send to end input processing

## Keypad Mapping

```
0: space
1: &'(
2: ABC
3: DEF
4: GHI
5: JKL
6: MNO
7: PQRS
8: TUV
9: WXYZ
```

## Examples

- `2#` → `A` (press 2 once)
- `22#` → `B` (press 2 twice)
- `222#` → `C` (press 2 three times)
- `222 2 22#` → `CAB` (C, pause, A, pause, B)
- `44 33 555 555 666#` → `HELLO`
- `4433555555666#` → `HELLO`
- `2 22 *#` → `A` (A, B, then backspace removes B)

## Project Structure

```
KeypadTextProcessor/
├── KeypadTextProcessor/
│   ├── Core/                           # Core business logic
│   │   ├── IKeypadProcessor.cs         # Strategy interface for keypad processing
│   │   ├── IInputTokenizer.cs          # Interface for input tokenization
│   │   ├── MultiTapProcessor.cs        # Multi-tap strategy implementation
│   │   ├── DefaultTokenizer.cs         # Default tokenization logic
│   │   └── OldPhonePad.cs              # Main facade class
│   ├── KeypadTextProcessor.csproj
│   └── Program.cs                      # Demo program
├── KeypadTextProcessor.Tests/
│   ├── KeypadTextProcessor.Tests.csproj
│   ├── OldPhonePadBasicTests.cs        # Basic functionality tests
│   ├── OldPhonePadBasicAITests.cs      # AI-generated basic tests
│   ├── OldPhonePadEdgeCaseAITests.cs   # AI-generated edge case tests
│   └── OldPhonePadExhaustiveTests.cs   # Exhaustive test coverage
├── .github/
│   └── workflows/
│       └── ci.yml                      # CI/CD pipeline
├── .gitignore
├── KeypadTextProcessor.sln
└── README.md
```

## Prerequisites

- .NET 10.0 SDK or later
- Visual Studio, VS Code, or any C# compatible IDE

## Installation

1. Install .NET 10.0 SDK from [Microsoft's official site](https://dotnet.microsoft.com/download)

   **For macOS:**
   ```bash
   # Using Homebrew
   brew install --cask dotnet

   # Or download directly from Microsoft
   ```

   **For Windows:**
   - Download and run the installer from the official .NET website

   **For Linux:**
   ```bash
   # Ubuntu/Debian
   sudo apt-get update
   sudo apt-get install -y dotnet-sdk-8.0
   ```

## Building and Running

1. **Clone or navigate to the project directory:**
   ```bash
   cd keypad-text-processor
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run the tests:**
   ```bash
   dotnet test
   ```

5. **Run the demo program:**
   ```bash
   dotnet run --project KeypadTextProcessor
   ```

## Usage

### As a Library

```csharp
using KeypadTextProcessor.Core;

string result = OldPhonePad.ProcessInput("222 2 22#");
Console.WriteLine(result); // Output: "CAB"
```

### Interactive Demo

Run the program to try the interactive mode:
```bash
dotnet run --project KeypadTextProcessor
```

## Implementation Details

### Architecture

The project follows SOLID principles and uses design patterns for maintainability and extensibility:

- **Strategy Pattern**: `IKeypadProcessor` allows different processing strategies (e.g., `MultiTapProcessor`)
- **Dependency Injection**: Components are loosely coupled through interfaces
- **Facade Pattern**: `OldPhonePad` acts as a facade for the entire system
- **Separation of Concerns**:
    - `IInputTokenizer` handles input parsing
    - `IKeypadProcessor` handles character conversion logic
- **Testable**: Every core components are independently testable.
- **Extensible**: 
  - Custom mapping
  - Custom tokenizer
  - T9 processor
  - Streaming input processor

### Core Algorithm

The `OldPhonePad.ProcessInput()` method:

1. **Tokenization**: `DefaultTokenizer` splits input into tokens
   - Groups consecutive identical digits
   - Treats `*` and `#` as special tokens
2. **Processing**: `MultiTapProcessor` converts tokens to characters
   - Consecutive identical digits → convert to corresponding letter
   - `*` → remove last character (backspace)
   - `#` → stop processing (send)
   - Invalid sequences → ignored
3. **Letter Mapping**: Uses press count to index into letter arrays with wrapping

### Key Features

- **Robust Input Parsing**: Handles spaces, special characters, and mixed sequences
- **Edge Case Handling**: 
  - Too many presses for a key, respects periodicity
  - Backspace on empty string
  - Multiple consecutive backspaces
  - Missing or early send commands
- **Null Safety**: Handles null and empty inputs gracefully

### Test Coverage

The project includes comprehensive tests covering:

- **Basic Functionality**: Single letters, multiple letters, key combinations
- **Special Characters**: Backspace behavior, send command
- **Edge Cases**: Invalid inputs, boundary conditions, error scenarios
- **Integration**: Complex sequences combining all features

## TDD Approach

This project was developed using Test-Driven Development:

1. **Red**: Write failing tests first
2. **Green**: Implement minimal code to pass tests
3. **Refactor**: Improve code while maintaining test coverage


## API Reference

### `OldPhonePad.ProcessInput(string input)`

**Parameters:**
- `input` (string): The keypad input string ending with '#'

**Returns:**
- `string`: The converted text output

**Example:**
```csharp
string result = OldPhonePad.ProcessInput("44 33 555 555 666#");
// Returns: "HELLO"
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Write tests for new functionality
4. Implement the feature
5. Ensure all tests pass
6. Submit a pull request

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.

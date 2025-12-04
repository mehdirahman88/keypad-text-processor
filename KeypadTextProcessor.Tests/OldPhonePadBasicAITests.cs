using Xunit;

namespace KeypadTextProcessor.Tests
{
    public class OldPhonePadBasicAITests
    {
        [Fact]
        public void OldPhonePad_SingleLetterA_ReturnsA()
        {
            // Arrange
            string input = "2#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("A", result);
        }

        [Fact]
        public void OldPhonePad_SingleLetterB_ReturnsB()
        {
            // Arrange
            string input = "22#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("B", result);
        }

        [Fact]
        public void OldPhonePad_SingleLetterC_ReturnsC()
        {
            // Arrange
            string input = "222#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("C", result);
        }

        [Fact]
        public void OldPhonePad_ExampleFromProblem_ReturnsCAB()
        {
            // Arrange - "222 2 22" should return "CAB"
            string input = "222 2 22#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("CAB", result);
        }

        [Fact]
        public void OldPhonePad_MultipleLettersFromDifferentKeys_ReturnsCorrectString()
        {
            // Arrange - 2(A) 3(D) 4(G)
            string input = "2 3 4#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("ADG", result);
        }

        [Fact]
        public void OldPhonePad_BackspaceRemovesLastCharacter_ReturnsCorrectString()
        {
            // Arrange - A, B, backspace should return A
            string input = "2 22 *#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("A", result);
        }

        [Fact]
        public void OldPhonePad_EmptyInputWithSend_ReturnsEmptyString()
        {
            // Arrange
            string input = "#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_AllLettersFromKey2_ReturnsABC()
        {
            // Arrange
            string input = "2 22 222#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("ABC", result);
        }

        [Fact]
        public void OldPhonePad_AllLettersFromKey3_ReturnsDEF()
        {
            // Arrange
            string input = "3 33 333#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("DEF", result);
        }

        [Fact]
        public void OldPhonePad_AllLettersFromKey9_ReturnsWXYZ()
        {
            // Arrange
            string input = "9 99 999 9999#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("WXYZ", result);
        }
    }
}

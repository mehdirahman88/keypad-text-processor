using Xunit;

namespace KeypadTextProcessor.Tests
{
    public class OldPhonePadEdgeCaseAITests
    {
        [Fact]
        public void OldPhonePad_MultipleBackspaces_HandlesCorrectly()
        {
            // Arrange - Add A, B, then backspace twice
            string input = "2 22 * *#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_BackspaceOnEmptyString_DoesNothing()
        {
            // Arrange
            string input = "*#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_InvalidKeyPressed_IgnoresInvalidKey()
        {
            // Arrange - 1 is not a valid key for letters
            string input = "2 1 22#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("AB", result);
        }

        [Fact]
        public void OldPhonePad_TooManyPressesOnKey_IgnoresExcess()
        {
            // Arrange - Key 2 only has 3 letters (ABC), so 2222 should be ignored
            string input = "2222#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_MixedValidAndInvalidSequences_ProcessesValidOnly()
        {
            // Arrange
            string input = "2 0000 22 1111 222#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("ABC", result);
        }

        [Fact]
        public void OldPhonePad_OnlySpaces_ReturnsEmpty()
        {
            // Arrange
            string input = "   #";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_NullInput_ReturnsEmpty()
        {
            // Arrange
            string input = null;
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_EmptyString_ReturnsEmpty()
        {
            // Arrange
            string input = "";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("", result);
        }

        [Fact]
        public void OldPhonePad_ComplexSequenceWithBackspaces_HandlesCorrectly()
        {
            // Arrange - HELLO -> backspace -> backspace -> WORLD
            string input = "44 33 555 555 666 * * 9 666 777 555 3#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("HELWORLD", result);
        }

        [Fact]
        public void OldPhonePad_AllKeys2Through9_ReturnsCorrectLetters()
        {
            // Arrange - First letter from each key
            string input = "2 3 4 5 6 7 8 9#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("ADGJMPTW", result);
        }

        [Fact]
        public void OldPhonePad_Key7WithAllLetters_ReturnsPQRS()
        {
            // Arrange - Key 7 has 4 letters: PQRS
            string input = "7 77 777 7777#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("PQRS", result);
        }

        [Fact]
        public void OldPhonePad_MixedKeysAndNumbers_ProcessesOnlyValidKeys()
        {
            // Arrange - Mix of valid keys (2-9) and invalid (0,1)
            string input = "2 0 3 1 4#";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("ADG", result);
        }

        [Fact]
        public void OldPhonePad_SendInMiddle_StopsProcessing()
        {
            // Arrange - Should stop at # and ignore everything after
            string input = "2 22#222 333";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("AB", result);
        }

        [Fact]
        public void OldPhonePad_NoSendAtEnd_ProcessesEntireInput()
        {
            // Arrange - Input without # at the end
            string input = "2 22 222";
            
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal("ABC", result);
        }

        [Theory]
        [InlineData("2#", "A")]
        [InlineData("22#", "B")]
        [InlineData("222#", "C")]
        [InlineData("3#", "D")]
        [InlineData("33#", "E")]
        [InlineData("333#", "F")]
        [InlineData("4#", "G")]
        [InlineData("44#", "H")]
        [InlineData("444#", "I")]
        [InlineData("5#", "J")]
        [InlineData("55#", "K")]
        [InlineData("555#", "L")]
        [InlineData("6#", "M")]
        [InlineData("66#", "N")]
        [InlineData("666#", "O")]
        [InlineData("7#", "P")]
        [InlineData("77#", "Q")]
        [InlineData("777#", "R")]
        [InlineData("7777#", "S")]
        [InlineData("8#", "T")]
        [InlineData("88#", "U")]
        [InlineData("888#", "V")]
        [InlineData("9#", "W")]
        [InlineData("99#", "X")]
        [InlineData("999#", "Y")]
        [InlineData("9999#", "Z")]
        public void OldPhonePad_AllIndividualLetters_ReturnsCorrectLetter(string input, string expected)
        {
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal(expected, result);
        }
    }
}

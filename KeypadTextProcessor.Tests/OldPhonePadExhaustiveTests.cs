using Xunit;

namespace KeypadTextProcessor.Tests
{
    public class OldPhonePadExhaustiveTests
    {
        [Theory]
        [InlineData("0#", " ")]
        [InlineData("1#", "&")]
        [InlineData("11#", "'")]
        [InlineData("111#", "(")]
        [InlineData("2 0 3 1 4#", "A D&G")]
        [InlineData("2 1 22#", "A&B")]
        [InlineData("2 0 3 1 4#", "A D&G")]
        [InlineData("4448117777066655#", "IT'S OK")]
        public void OldPhonePad_SpaceAndNonAlphbeticKeys_ReturnsExpected(string input, string expected)
        {
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("00000#", " ")]
        [InlineData("20 02#", "A  A")]
        [InlineData("2 0000 22 1111 222#", "A B&C")]
        [InlineData("2222#", "A")]
        public void OldPhonePad_KeyMultiplicity_ReturnsExpected(string input, string expected)
        {
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("2 2 2 *#", "AA")]
        [InlineData("2 2 2 **#", "A")]
        [InlineData("2 2 2 * *#", "A")] // whitespace token between non-numeric key
        [InlineData("2 2 2 ***#", "")]
        [InlineData("2 2 2 ****#", "")] // edge case: extra backspace on empty screen
        [InlineData("2 2 ****#", "")] // edge case: extra backspace on empty screen
        [InlineData("****#", "")] // edge case: backspace on initial screen
        [InlineData("****2#", "A")] // edge case: backspace on initial screen and keypress
        public void OldPhonePad_BackSpaceTests_ReturnsExpected(string input, string expected)
        {
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal(expected, result);
        }
    }
}
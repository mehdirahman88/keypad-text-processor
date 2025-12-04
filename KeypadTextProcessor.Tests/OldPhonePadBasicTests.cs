using Xunit;

// OldPhonePad(“33#”) => output: E
// OldPhonePad(“227*#”) => output: B
// OldPhonePad(“4433555 555666#”) => output: HELLO
// OldPhonePad(“8 88777444666*664#”) => output: ?????

namespace KeypadTextProcessor.Tests
{
    public class OldPhonePadBasicTests
    {
        [Theory]
        [InlineData("227*#", "B")]
        [InlineData("4433555 555666#", "HELLO")]
        [InlineData("8 88777444666*664#", "TURING")]
        public void OldPhonePad_SamplesWithoutSpaceToken_ReturnsExpected(string input, string expected)
        {
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("33#", "E")]
        [InlineData("33 #", "E")]
        [InlineData("22 7 *#", "B")]
        [InlineData("22 7*#", "B")]
        [InlineData("44 33 555 555 666#", "HELLO")]
        [InlineData("44 33 555 555 666 #", "HELLO")]
        [InlineData("8 88 777 444 666 * 66 4#", "TURING")]
        [InlineData("8 88 777 444 666*66 4#", "TURING")]
        public void OldPhonePad_SamplesInsertedSpaceToken_ReturnsExpected(string input, string expected)
        {
            // Act
            string result = OldPhonePad.ProcessInput(input);
            
            // Assert
            Assert.Equal(expected, result);
        }
    }
}
using Task1;

namespace Task1Tests;

public class StringCompressorTests
{
    [Theory]
    [InlineData("aaabbcccdde", "a3b2c3d2e")]
    [InlineData("abc", "abc")]
    [InlineData("aaaa", "a4")]
    [InlineData("aaaaaaaaaa", "a10")]
    [InlineData("a", "a")]
    public void Compress_ValidInput_ReturnsCompressedString(
        string input,
        string expected)
    {
        string result = StringCompressor.Compress(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("a3b2c3d2e", "aaabbcccdde")]
    [InlineData("abc", "abc")]
    [InlineData("a4", "aaaa")]
    [InlineData("a10", "aaaaaaaaaa")]
    [InlineData("a", "a")]
    public void Decompress_ValidInput_ReturnsOriginalString(
        string input,
        string expected)
    {
        string result = StringCompressor.Decompress(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Compress_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => StringCompressor.Compress(null));
    }

    [Fact]
    public void Compress_EmptyInput_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => StringCompressor.Compress(string.Empty));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("abC")]
    [InlineData("abc1")]
    public void Compress_InputContainsInvalidSymbol_ThrowsArgumentException(
        string input)
    {
        Assert.Throws<ArgumentException>(
            () => StringCompressor.Compress(input));
    }

    [Fact]
    public void Decompress_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => StringCompressor.Decompress(null));
    }

    [Fact]
    public void Decompress_EmptyInput_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => StringCompressor.Decompress(string.Empty));
    }

    [Theory]
    [InlineData("A2")]
    [InlineData("2a")]
    [InlineData("a-b")]
    public void Decompress_InputContainsInvalidSymbol_ThrowsFormatException(
        string input)
    {
        Assert.Throws<FormatException>(
            () => StringCompressor.Decompress(input));
    }

    [Theory]
    [InlineData("a0")]
    [InlineData("a01")]
    public void Decompress_CountStartsWithZero_ThrowsFormatException(
        string input)
    {
        Assert.Throws<FormatException>(
            () => StringCompressor.Decompress(input));
    }

    [Fact]
    public void Decompress_CountEqualsOne_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(
            () => StringCompressor.Decompress("a1"));
    }

    [Theory]
    [InlineData("aaabbcccdde")]
    [InlineData("abc")]
    [InlineData("aaaaaaaaaaaa")]
    public void CompressAndDecompress_ValidInput_ReturnsOriginalString(
        string input)
    {
        string compressed = StringCompressor.Compress(input);
        string decompressed = StringCompressor.Decompress(compressed);

        Assert.Equal(input, decompressed);
    }
}
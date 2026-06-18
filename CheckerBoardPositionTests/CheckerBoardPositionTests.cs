using ChessExample;
using Xunit;

namespace ChessExample.Tests;

public class CheckerBoardPositionTests
{
    [Theory]
    [InlineData(1, 1, 'A')]
    [InlineData(8, 8, 'H')]
    [InlineData(4, 5, 'D')]
    public void Constructor_ValidCoordinates_CreatesPosition(
        byte x,
        byte y,
        char expectedLetter)
    {
        var position = new CheckerBoardPosition(x, y);

        Assert.Equal(x, position.X);
        Assert.Equal(y, position.Y);
        Assert.Equal(expectedLetter, position.XLetter);
    }

    [Theory]
    [InlineData((byte)0)]
    [InlineData((byte)9)]
    public void Constructor_InvalidX_ThrowsArgumentOutOfRangeException(byte x)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CheckerBoardPosition(x, 1));
    }

    [Theory]
    [InlineData((byte)0)]
    [InlineData((byte)9)]
    public void Constructor_InvalidY_ThrowsArgumentOutOfRangeException(byte y)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new CheckerBoardPosition(1, y));
    }

    [Theory]
    [InlineData(1, 1, "A1")]
    [InlineData(8, 8, "H8")]
    [InlineData(3, 7, "C7")]
    public void ToString_ReturnsChessNotation(
        byte x,
        byte y,
        string expected)
    {
        var position = new CheckerBoardPosition(x, y);

        Assert.Equal(expected, position.ToString());
    }

    [Theory]
    [InlineData("A1", 1, 1)]
    [InlineData("H8", 8, 8)]
    [InlineData("D5", 4, 5)]
    public void Parse_ValidString_ReturnsPosition(
        string text,
        byte expectedX,
        byte expectedY)
    {
        var position = CheckerBoardPosition.Parse(text, null);

        Assert.Equal(expectedX, position.X);
        Assert.Equal(expectedY, position.Y);
    }

    [Theory]
    [InlineData("")]
    [InlineData("A0")]
    [InlineData("A9")]
    [InlineData("I1")]
    [InlineData("AA")]
    [InlineData("1A")]
    public void Parse_InvalidString_ThrowsFormatException(string text)
    {
        Assert.Throws<FormatException>(
            () => CheckerBoardPosition.Parse(text, null));
    }

    [Theory]
    [InlineData("A1", 1, 1)]
    [InlineData("H8", 8, 8)]
    public void TryParse_ValidString_ReturnsTrue(
        string text,
        byte expectedX,
        byte expectedY)
    {
        var success = CheckerBoardPosition.TryParse(text, null, out var position);

        Assert.True(success);
        Assert.NotNull(position);
        Assert.Equal(expectedX, position.X);
        Assert.Equal(expectedY, position.Y);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("A0")]
    [InlineData("I1")]
    [InlineData("AB")]
    public void TryParse_InvalidString_ReturnsFalse(string? text)
    {
        var success = CheckerBoardPosition.TryParse(text, null, out var position);

        Assert.False(success);
        Assert.Null(position);
    }
}
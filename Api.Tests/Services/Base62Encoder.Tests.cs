using UrlShortener.Services;

namespace UrlShortener.Tests.Services;

public class Base62EncoderTests
{
    [Theory]
    [InlineData(0, "0")]
    [InlineData(1, "1")]
    [InlineData(9, "9")]
    [InlineData(10, "a")]
    [InlineData(35, "z")]
    [InlineData(36, "A")]
    [InlineData(61, "Z")]
    [InlineData(62, "10")]
    [InlineData(125, "21")]
    [InlineData(755, "cb")]
    [InlineData(3843, "ZZ")]
    [InlineData(3844, "100")]
    [InlineData(238327, "ZZZ")]
    [InlineData(238328, "1000")]
    public void Encode_ValidNumbers_ReturnsExpectedBase62String(int number, string expected)
    {
        // Act
        var result = Base62Encoder.Encode(number);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Encode_NegativeNumber_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var number = -1;

        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => Base62Encoder.Encode(number));
        Assert.Equal("number", exception.ParamName);
    }
}
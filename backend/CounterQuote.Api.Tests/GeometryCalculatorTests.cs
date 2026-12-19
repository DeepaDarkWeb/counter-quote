
using CounterQuote.Api.Services;

namespace CounterQuote.Api.Tests;

public class GeometryCalculatorTests
{
    private readonly GeometryCalculator _calculator = new();

    [Fact]
    public void CalculateRectangleArea_ValidDimensions_ReturnsCorrectArea()
    {
        // Arrange
        decimal width = 120;
        decimal depth = 25;

        // Act
        decimal result = _calculator.CalculateRectangleArea(width, depth);

        // Assert
        Assert.Equal(20.833333333333333333333333333m, result);
    }

    [Fact]
    public void CalculateRectangleArea_144By24_Returns24SquareFeet()
    {
        decimal result = _calculator.CalculateRectangleArea(144, 24);

        Assert.Equal(24m, result);
    }

    [Fact]
    public void CalculateRectangleArea_60By30_Returns12Point5SquareFeet()
    {
        decimal result = _calculator.CalculateRectangleArea(60, 30);

        Assert.Equal(12.5m, result);
    }

    [Theory]
    [InlineData(0, 30)]
    [InlineData(120, 0)]
    [InlineData(-10, 30)]
    [InlineData(120, -5)]
    public void CalculateRectangleArea_InvalidDimensions_ThrowsException(
        decimal width,
        decimal depth)
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateRectangleArea(width, depth));
    }


    [Fact]
    public void CalculateLShapeArea_ValidDimensions_ReturnsCorrectArea()
    {
        decimal result = _calculator.CalculateLShapeArea(
            120, 25,
            60, 25);

        Assert.Equal(31.25m, result);
    }

    [Fact]
    public void CalculateLShapeArea_InvalidDimensions_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateLShapeArea(
                120, 25,
                0, 25));
    }


    [Fact]
    public void CalculateUShapeArea_ValidDimensions_ReturnsCorrectArea()
    {
        decimal result = _calculator.CalculateUShapeArea(
            120, 25,
            60, 25,
            120, 25);

        Assert.Equal(
            52.083333333333333333333333333m,
            result);
    }

    [Fact]
    public void CalculateUShapeArea_InvalidDimensions_ThrowsException()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateUShapeArea(
                120, 25,
                0, 25,
                120, 25));
    }

[Fact]
public void CalculateRectanglePerimeter_ShouldReturnLinearFeet()
{
    var calculator = new GeometryCalculator();

    var result = calculator.CalculateRectanglePerimeter(120, 25);

    Assert.Equal(24.166666666666666666666666667m, result);
}
}

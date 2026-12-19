
using CounterQuote.Api.Services;

public class QuoteCalculatorTests
{
    private readonly QuoteCalculator _calculator = new();

    [Theory]
    [InlineData("Granite", 10, 500)]
    [InlineData("Quartz", 10, 650)]
    [InlineData("Marble", 10, 750)]
    public void CalculateMaterialCost_ShouldReturnCorrectCost(
        string material,
        decimal area,
        decimal expected)
    {
        var result = _calculator.CalculateMaterialCost(material, area);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void CalculateFabricationCost_ShouldReturnCorrectCost()
    {
        var result = _calculator.CalculateFabricationCost(10);

        Assert.Equal(150m, result);
    }

    [Fact]
    public void CalculateEdgeCost_ShouldReturnCorrectCost()
    {
        var result = _calculator.CalculateEdgeCost("Bullnose", 20);

        Assert.Equal(240m, result);
    }

    [Fact]
    public void CalculateSinkCutoutCost_ShouldReturnCorrectCost()
    {
        var result = _calculator.CalculateSinkCutoutCost(2);

        Assert.Equal(300m, result);
    }

    [Fact]
    public void CalculateInstallationCost_ShouldReturnCorrectCost()
    {
        var result = _calculator.CalculateInstallationCost(10);

        Assert.Equal(100m, result);
    }

    [Fact]
    public void CalculateMaterialCost_ShouldRejectUnsupportedMaterial()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateMaterialCost("Wood", 10));
    }

    [Fact]
    public void CalculateEdgeCost_ShouldRejectNegativeLength()
    {
        Assert.Throws<ArgumentException>(
            () => _calculator.CalculateEdgeCost("Eased", -5));
    }


    [Fact]
    public void CalculateQuote_ShouldReturnCorrectTotal()
    {
        var calculator = new QuoteCalculator();

        var result = calculator.CalculateQuote(
            "Quartz",
            20,
            "Eased",
            10,
            1,
            true, "Standard",
            4);

        Assert.Equal(1300m, result.MaterialCost);
        Assert.Equal(300m, result.FabricationCost);
        Assert.Equal(80m, result.EdgeCost);
        Assert.Equal(150m, result.SinkCutoutCost);
        Assert.Equal(200m, result.InstallationCost);
        Assert.Equal(2030m, result.TotalCost);
    }

    [Fact]
    public void CalculateQuote_ShouldExcludeInstallationWhenNotSelected()
    {
        var calculator = new QuoteCalculator();

        var result = calculator.CalculateQuote(
            "Granite",
            10,
            "Bullnose",
            5,
            0,
            false
            ,
            "Standard",
            4);

        Assert.Equal(0m, result.InstallationCost);
        Assert.Equal(710m, result.TotalCost);
    }

    [Fact]
    public void CalculateQuote_ShouldRejectUnsupportedMaterial()
    {
        var calculator = new QuoteCalculator();

        Assert.Throws<ArgumentException>(() =>
            calculator.CalculateQuote(
                "Wood",
                20,
                "Eased",
                10,
                1,
                true,

            "Standard",
            4));
    }


[Theory]
[InlineData("Standard", 4, 0)]
[InlineData("Rounded", 4, 60)]
[InlineData("Beveled", 4, 40)]
public void CalculateCornerCost_ShouldReturnCorrectCost(
    string cornerType,
    int numberOfCorners,
    decimal expected)
{
    var result = _calculator.CalculateCornerCost(
        cornerType,
        numberOfCorners);

    Assert.Equal(expected, result);
}

[Fact]
public void CalculateCornerCost_ShouldRejectUnsupportedCornerType()
{
    Assert.Throws<ArgumentException>(
        () => _calculator.CalculateCornerCost("Invalid", 4));
}

[Fact]
public void CalculateCornerCost_ShouldRejectNegativeCornerCount()
{
    Assert.Throws<ArgumentException>(
        () => _calculator.CalculateCornerCost("Rounded", -1));
}


}

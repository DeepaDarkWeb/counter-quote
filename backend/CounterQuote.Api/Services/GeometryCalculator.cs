
namespace CounterQuote.Api.Services;

public class GeometryCalculator
{
    private const decimal SquareInchesPerSquareFoot = 144m;

    public decimal CalculateRectangleArea(
        decimal widthInches,
        decimal depthInches)
    {
        if (widthInches <= 0 || depthInches <= 0)
            throw new ArgumentException(
                "Width and depth must be greater than zero.");

        return widthInches * depthInches
            / SquareInchesPerSquareFoot;
    }


    public decimal CalculateLShapeArea(
        decimal firstWidth,
        decimal firstDepth,
        decimal secondWidth,
        decimal secondDepth)
    {
        if (firstWidth <= 0 || firstDepth <= 0 ||
            secondWidth <= 0 || secondDepth <= 0)
        {
            throw new ArgumentException(
                "All dimensions must be greater than zero.");
        }

        decimal firstArea = firstWidth * firstDepth;
        decimal secondArea = secondWidth * secondDepth;

        return (firstArea + secondArea) / 144m;
    }


    public decimal CalculateUShapeArea(
        decimal leftWidth,
        decimal leftDepth,
        decimal middleWidth,
        decimal middleDepth,
        decimal rightWidth,
        decimal rightDepth)
    {
        if (leftWidth <= 0 || leftDepth <= 0 ||
            middleWidth <= 0 || middleDepth <= 0 ||
            rightWidth <= 0 || rightDepth <= 0)
        {
            throw new ArgumentException(
                "All dimensions must be greater than zero.");
        }

        decimal leftArea = leftWidth * leftDepth;
        decimal middleArea = middleWidth * middleDepth;
        decimal rightArea = rightWidth * rightDepth;

        return (leftArea + middleArea + rightArea) / 144m;
    }

public decimal CalculateRectanglePerimeter(
    decimal widthInches,
    decimal depthInches)
{
    if (widthInches <= 0 || depthInches <= 0)
        throw new ArgumentException(
            "Width and depth must be greater than zero.");

    decimal perimeterInches = 2 * (widthInches + depthInches);

    return perimeterInches / 12m;
}
}

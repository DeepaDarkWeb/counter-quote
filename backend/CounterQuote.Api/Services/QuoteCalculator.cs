
namespace CounterQuote.Api.Services;

public class QuoteCalculator
{
    private const decimal GranitePricePerSqFt = 50m;
    private const decimal QuartzPricePerSqFt = 65m;
    private const decimal MarblePricePerSqFt = 75m;

    private const decimal FabricationPricePerSqFt = 15m;
    private const decimal InstallationPricePerSqFt = 10m;
    private const decimal SinkCutoutPrice = 150m;

    private const decimal EasedEdgePricePerLinearFt = 8m;
    private const decimal BullnoseEdgePricePerLinearFt = 12m;
    private const decimal OgeeEdgePricePerLinearFt = 18m;

    // Additional corner treatment prices
    private const decimal StandardCornerPrice = 0m;
    private const decimal RoundedCornerPrice = 15m;
    private const decimal BeveledCornerPrice = 10m;

public decimal CalculateMaterialCost(
    string material,
    decimal areaSquareFeet)
{
    if (string.IsNullOrWhiteSpace(material))
        throw new ArgumentException("Material is required.");

    if (areaSquareFeet <= 0)
        throw new ArgumentException(
            "Area must be greater than zero.");

    decimal pricePerSqFt = material.ToLowerInvariant() switch
    {
        "granite" => GranitePricePerSqFt,
        "quartz" => QuartzPricePerSqFt,
        "marble" => MarblePricePerSqFt,
        _ => throw new ArgumentException(
            "Unsupported material.")
    };

    return pricePerSqFt * areaSquareFeet;
}

    public decimal CalculateFabricationCost(decimal areaSquareFeet)
    {
        if (areaSquareFeet <= 0)
            throw new ArgumentException(
                "Area must be greater than zero.");

        return FabricationPricePerSqFt * areaSquareFeet;
    }

    public decimal CalculateEdgeCost(
    string edgeType,
    decimal edgeLengthLinearFeet)
{
    if (string.IsNullOrWhiteSpace(edgeType))
        throw new ArgumentException("Edge type is required.");

    if (edgeLengthLinearFeet < 0)
        throw new ArgumentException(
            "Edge length cannot be negative.");

    decimal pricePerLinearFoot = edgeType.ToLowerInvariant() switch
    {
        "eased" => EasedEdgePricePerLinearFt,
        "bullnose" => BullnoseEdgePricePerLinearFt,
        "ogee" => OgeeEdgePricePerLinearFt,
        _ => throw new ArgumentException("Unsupported edge type.")
    };

    return pricePerLinearFoot * edgeLengthLinearFeet;
}

    public decimal CalculateSinkCutoutCost(int numberOfSinkCutouts)
    {
        if (numberOfSinkCutouts < 0)
            throw new ArgumentException(
                "Number of sink cutouts cannot be negative.");

        return numberOfSinkCutouts * SinkCutoutPrice;
    }

  public decimal CalculateCornerCost(string cornerType, int numberOfCorners)
{
    if (string.IsNullOrWhiteSpace(cornerType))
        throw new ArgumentException("Corner type is required.");

    if (numberOfCorners < 0)
        throw new ArgumentException("Number of corners cannot be negative.");

    decimal pricePerCorner = cornerType.ToLowerInvariant() switch
    {
        "standard" => StandardCornerPrice,
        "rounded" => RoundedCornerPrice,
        "beveled" => BeveledCornerPrice,
        _ => throw new ArgumentException("Unsupported corner type.")
    };

    return pricePerCorner * numberOfCorners;
}

    public decimal CalculateInstallationCost(decimal areaSquareFeet)
    {
        if (areaSquareFeet <= 0)
            throw new ArgumentException(
                "Area must be greater than zero.");

        return InstallationPricePerSqFt * areaSquareFeet;
    }


   
public QuoteBreakdown CalculateQuote(
    string material,
    decimal areaSquareFeet,
    string edgeType,
    decimal chargeableEdgeLength,
    int numberOfSinkCutouts,
    bool includeInstallation,
    string cornerType,
    int numberOfCorners)
{
    decimal materialCost = CalculateMaterialCost(material, areaSquareFeet);
    decimal fabricationCost = CalculateFabricationCost(areaSquareFeet);
    decimal edgeCost = CalculateEdgeCost(edgeType, chargeableEdgeLength);
    decimal cornerCost = CalculateCornerCost(cornerType, numberOfCorners);
    decimal sinkCost = CalculateSinkCutoutCost(numberOfSinkCutouts);

    decimal installationCost = includeInstallation
        ? CalculateInstallationCost(areaSquareFeet)
        : 0m;

    decimal totalCost =
        materialCost +
        fabricationCost +
        edgeCost +
        cornerCost +
        sinkCost +
        installationCost;

    return new QuoteBreakdown
    {
        AreaSquareFeet = areaSquareFeet,
        MaterialCost = materialCost,
        FabricationCost = fabricationCost,
        EdgeCost = edgeCost,
        CornerCost = cornerCost,
        NumberOfCorners = numberOfCorners,
        SinkCutoutCost = sinkCost,
        InstallationCost = installationCost,
        TotalCost = totalCost
    };
}

}

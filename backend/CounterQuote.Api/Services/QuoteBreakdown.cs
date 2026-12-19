
namespace CounterQuote.Api.Services;

public class QuoteBreakdown
{
    public decimal AreaSquareFeet { get; set; }
    public decimal MaterialCost { get; set; }
    public decimal FabricationCost { get; set; }
    public decimal EdgeCost { get; set; }
    public decimal SinkCutoutCost { get; set; }
    public decimal InstallationCost { get; set; }
    public decimal TotalCost { get; set; }
    public decimal CornerCost { get; set; }

    public int NumberOfCorners { get; set; }
}

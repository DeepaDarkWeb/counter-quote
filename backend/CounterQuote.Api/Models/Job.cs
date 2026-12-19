using System.ComponentModel.DataAnnotations;

namespace CounterQuote.Api.Models;

public class Job
{
    public int Id { get; set; }

    [Required]
    public string CustomerName { get; set; } = "";

    public string Material { get; set; } = "";

    public DateTime CreatedDate { get; set; }

    // Countertop details
    public string Shape { get; set; } = "Rectangle";

    public decimal Width { get; set; }
    public decimal Depth { get; set; }

    public decimal LHorizontalLength { get; set; }
    public decimal LHorizontalDepth { get; set; }
    public decimal LVerticalLength { get; set; }
    public decimal LVerticalWidth { get; set; }

    public decimal ULeftLength { get; set; }
    public decimal ULeftWidth { get; set; }
    public decimal UMiddleLength { get; set; }
    public decimal UMiddleDepth { get; set; }
    public decimal URightLength { get; set; }
    public decimal URightWidth { get; set; }

    // Pricing options
    public string EdgeType { get; set; } = "Eased";
    public decimal EdgeLength { get; set; }
    public int SinkCutouts { get; set; }
    public bool IncludeInstallation { get; set; }
    public string CornerType { get; set; } = "Standard";
    public int NumberOfCorners { get; set; }

    // Quotation
    public decimal AreaSquareFeet { get; set; }
    public decimal MaterialCost { get; set; }
    public decimal FabricationCost { get; set; }
    public decimal EdgeCost { get; set; }
    public decimal CornerCost { get; set; }
    public decimal SinkCutoutCost { get; set; }
    public decimal InstallationCost { get; set; }
    public decimal TotalCost { get; set; }
}
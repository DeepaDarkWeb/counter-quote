
using System.ComponentModel.DataAnnotations;

namespace CounterQuote.Api.DTOs;

public class CalculateQuoteRequest
{
    [Required]
    public string Material { get; set; } = "";

    [Range(0.01, 100000)]
    public decimal AreaSquareFeet { get; set; }

    [Required]
    public string EdgeType { get; set; } = "";

    [Range(0, 100000)]
    public decimal ChargeableEdgeLength { get; set; }

    [Range(0, 100)]
    public int NumberOfSinkCutouts { get; set; }

    public bool IncludeInstallation { get; set; }
    public string CornerType { get; set; } = "Standard";

    public int NumberOfCorners { get; set; } = 4;
}

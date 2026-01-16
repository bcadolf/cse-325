using Microsoft.AspNetCore.Mvc;

namespace ContosoPizza.Controllers;

[ApiController]
[Route("[controller]")]


public class ReportsController : ControllerBase
{
    private readonly SalesReportService _reportService;

    public ReportsController(SalesReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("generate-summary")]
    public IActionResult Generate()
    {
        _reportService.GenerateSalesSummaryReport("sales-data", "sales-data/SalesSummary.txt");
        return Ok("Report generated");
    }
}

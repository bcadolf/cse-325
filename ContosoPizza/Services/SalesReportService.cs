using System.Text;
public class SalesReportService
{
    public void GenerateSalesSummaryReport(string salesDirectory, string outputFile)
{
    if (!Directory.Exists(salesDirectory))
    {
        Console.WriteLine($"Directory not found: {salesDirectory}");
        return;
    }

    var salesFiles = Directory.GetFiles(salesDirectory, "*.txt");

    decimal grandTotal = 0m;
    var details = new List<string>();

    foreach (var file in salesFiles)
    {
        string content = File.ReadAllText(file).Trim();

        if (decimal.TryParse(content, out decimal fileTotal))
        {
            grandTotal += fileTotal;

            string fileName = Path.GetFileName(file);
            details.Add($"  {fileName}: {fileTotal:C}");
        }
        else
        {
            Console.WriteLine($"Could not parse sales value in file: {file}");
        }
    }

    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {grandTotal:C}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var line in details)
    {
        report.AppendLine(line);
    }

    File.WriteAllText(outputFile, report.ToString());

    Console.WriteLine($"Sales summary report generated: {outputFile}");
}

}


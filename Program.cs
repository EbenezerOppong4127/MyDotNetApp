// THIS LINE STARTS THE PROGRAM — it calls the function below
GenerateSalesSummary("stores");

// ══════════════════════════════════════
// THE FUNCTION
// ══════════════════════════════════════
static void GenerateSalesSummary(string folderPath)
{
    string[] salesFiles = Directory.GetFiles(folderPath, "*.txt");
    decimal grandTotal = 0;
    var report = new System.Text.StringBuilder();
    var details = new System.Text.StringBuilder();

    details.AppendLine(" Details:");

    foreach (string file in salesFiles)
    {
        string content = File.ReadAllText(file);
        if (decimal.TryParse(content.Trim(), out decimal amount))
        {
            grandTotal += amount;
            string fileName = Path.GetFileName(file);
            details.AppendLine($"  {fileName}: {amount:C}");
        }
    }

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {grandTotal:C}");
    report.AppendLine();
    report.Append(details);

    string outputPath = Path.Combine(folderPath, "sales-summary.txt");
    File.WriteAllText(outputPath, report.ToString());
    Console.WriteLine(report.ToString());
    Console.WriteLine($"Report saved to: {outputPath}");
}

using System.Text;
using System.Text.Json;

/// <summary>
/// Custom HTML and JSON reporting for test results
/// Provides comprehensive test execution reports
/// </summary>
public static class CustomReporter
{
    private static readonly string ReportPath = ExecutionContext.ReportFolder;

    /// <summary>
    /// Generates HTML report from test results
    /// </summary>
    public static void GenerateHtmlReport(List<TestExecutionResult> results)
    {
        try
        {
            Console.WriteLine("[CustomReporter] Generating HTML report");

            var html = new StringBuilder();
            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html>");
            html.AppendLine("<head>");
            html.AppendLine("<title>Playwright Test Report</title>");
            html.AppendLine("<style>");
            html.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
            html.AppendLine("h1 { color: #333; }");
            html.AppendLine("table { border-collapse: collapse; width: 100%; }");
            html.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
            html.AppendLine("th { background-color: #4CAF50; color: white; }");
            html.AppendLine(".passed { background-color: #90EE90; }");
            html.AppendLine(".failed { background-color: #FFB6C6; }");
            html.AppendLine(".skipped { background-color: #FFFFE0; }");
            html.AppendLine("</style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            
            html.AppendLine($"<h1>Test Execution Report</h1>");
            html.AppendLine($"<p>Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
            
            // Summary
            var passed = results.Count(r => r.Status == "Passed");
            var failed = results.Count(r => r.Status == "Failed");
            var skipped = results.Count(r => r.Status == "Skipped");
            
            html.AppendLine($"<h2>Summary</h2>");
            html.AppendLine($"<p>Total Tests: {results.Count} | Passed: {passed} | Failed: {failed} | Skipped: {skipped}</p>");
            
            // Results table
            html.AppendLine("<h2>Test Results</h2>");
            html.AppendLine("<table>");
            html.AppendLine("<tr><th>Test Name</th><th>Status</th><th>Duration (ms)</th><th>Error Message</th></tr>");
            
            foreach (var result in results)
            {
                var cssClass = result.Status.ToLower();
                html.AppendLine($"<tr class='{cssClass}'>");
                html.AppendLine($"<td>{result.TestName}</td>");
                html.AppendLine($"<td>{result.Status}</td>");
                html.AppendLine($"<td>{result.DurationMs}</td>");
                html.AppendLine($"<td>{result.ErrorMessage ?? "-"}</td>");
                html.AppendLine("</tr>");
            }
            
            html.AppendLine("</table>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");

            string reportFilePath = Path.Combine(ReportPath, "TestReport.html");
            File.WriteAllText(reportFilePath, html.ToString());
            Console.WriteLine($"[CustomReporter] HTML report saved: {reportFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CustomReporter] Error generating HTML report: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates JSON report from test results
    /// </summary>
    public static void GenerateJsonReport(List<TestExecutionResult> results)
    {
        try
        {
            Console.WriteLine("[CustomReporter] Generating JSON report");

            var report = new
            {
                GeneratedAt = DateTime.Now,
                Summary = new
                {
                    TotalTests = results.Count,
                    Passed = results.Count(r => r.Status == "Passed"),
                    Failed = results.Count(r => r.Status == "Failed"),
                    Skipped = results.Count(r => r.Status == "Skipped"),
                    SuccessRate = (results.Count(r => r.Status == "Passed") * 100.0) / results.Count
                },
                TestResults = results
            };

            var json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            
            string reportFilePath = Path.Combine(ReportPath, "TestReport.json");
            File.WriteAllText(reportFilePath, json);
            Console.WriteLine($"[CustomReporter] JSON report saved: {reportFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CustomReporter] Error generating JSON report: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates CSV report from test results
    /// </summary>
    public static void GenerateCsvReport(List<TestExecutionResult> results)
    {
        try
        {
            Console.WriteLine("[CustomReporter] Generating CSV report");

            var csv = new StringBuilder();
            csv.AppendLine("TestName,Status,DurationMs,ErrorMessage");
            
            foreach (var result in results)
            {
                var errorMsg = result.ErrorMessage?.Replace(",", ";") ?? "";
                csv.AppendLine($"\"{result.TestName}\",\"{result.Status}\",\"{result.DurationMs}\",\"{errorMsg}\"");
            }

            string reportFilePath = Path.Combine(ReportPath, "TestReport.csv");
            File.WriteAllText(reportFilePath, csv.ToString());
            Console.WriteLine($"[CustomReporter] CSV report saved: {reportFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CustomReporter] Error generating CSV report: {ex.Message}");
        }
    }

    /// <summary>
    /// Logs test execution details
    /// </summary>
    public static void LogTestExecution(string testName, string message)
    {
        try
        {
            string logFilePath = Path.Combine(ReportPath, "ExecutionLog.txt");
            
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{testName}] {message}";
            
            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[CustomReporter] Error logging execution: {ex.Message}");
        }
    }
}

/// <summary>
/// Test execution result for reporting
/// </summary>
public class TestExecutionResult
{
    public string TestName { get; set; }
    public string Status { get; set; }
    public long DurationMs { get; set; }
    public string ErrorMessage { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}

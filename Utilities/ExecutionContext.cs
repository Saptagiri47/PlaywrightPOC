public static class ExecutionContext
{
    public static readonly string RunFolder =
        Path.Combine(
            Directory.GetCurrentDirectory(),
            "TestResults",
            $"Run_{DateTime.Now:yyyyMMdd_HHmmss}");

    public static readonly string ScreenshotFolder =
        Path.Combine(
            RunFolder,
            "Screenshots");

    public static readonly string ReportFolder =
        Path.Combine(
            RunFolder,
            "Reports");

    static ExecutionContext()
    {
        Directory.CreateDirectory(RunFolder);
        Directory.CreateDirectory(ScreenshotFolder);
        Directory.CreateDirectory(ReportFolder);
    }
}
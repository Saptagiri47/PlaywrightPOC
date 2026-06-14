using Microsoft.Playwright;

public static class ScreenshotHelper
{
    public static async Task CaptureAsync(
        IPage page,
        string screenshotName)
    {
        string filePath =
            Path.Combine(
                ExecutionContext.ScreenshotFolder,
                $"{screenshotName}_{DateTime.Now:HHmmss}.png");

        await page.ScreenshotAsync(
            new PageScreenshotOptions
            {
                Path = filePath,
                FullPage = true
            });

        Console.WriteLine(
            $"Screenshot saved: {filePath}");
    }
}
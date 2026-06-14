using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

public class BaseTest
{
    protected IPage Page;
    protected IBrowser Browser;
    protected IBrowserContext Context;
    protected const int RetryCount = 3;
    protected const int RetryDelayMs = 500;

    [SetUp]
    public async Task Setup()
    {
        try
        {
            Console.WriteLine($"\n=== Test Setup Started: {TestContext.CurrentContext.Test.Name} ===");
            Console.WriteLine($"Browser: {ConfigReader.Browser} | Headless: {ConfigReader.Headless}");

            var playwright = await Playwright.CreateAsync();
            Console.WriteLine("[Setup] Playwright instance created");

            Browser = await playwright.Chromium.LaunchAsync(
                new()
                {
                    Headless = ConfigReader.Headless,
                    Args = new[] { "--start-maximized" }
                });
            Console.WriteLine("[Setup] Browser launched successfully");

            Context = await Browser.NewContextAsync(
                new BrowserNewContextOptions
                {
                    ViewportSize = null,
                    RecordVideoDir = Path.Combine(ExecutionContext.RunFolder, "Videos")
                });
            Console.WriteLine("[Setup] Browser context created with video recording enabled");

            // Create traces directory
            var tracesDir = Path.Combine(ExecutionContext.RunFolder, "Traces");
            Directory.CreateDirectory(tracesDir);
            Console.WriteLine($"[Setup] Traces directory created: {tracesDir}");

            // Start tracing
            await Context.Tracing.StartAsync(
                new TracingStartOptions
                {
                    Screenshots = true,
                    Snapshots = true,
                    Sources = true
                });
            Console.WriteLine("[Setup] Tracing started with screenshots, snapshots, and sources");

            Page = await Context.NewPageAsync();
            Console.WriteLine("[Setup] Page created successfully");
            Console.WriteLine($"=== Test Setup Completed ===\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Setup] ERROR: Failed to setup test environment: {ex.Message}");
            Console.WriteLine($"[Setup] Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    [TearDown]
    public async Task TearDown()
    {
        try
        {
            Console.WriteLine($"\n=== Test TearDown Started: {TestContext.CurrentContext.Test.Name} ===");

            var testStatus = TestContext.CurrentContext.Result.Outcome.Status;
            Console.WriteLine($"Test Status: {testStatus}");

            // Capture failure screenshot
            if (testStatus == TestStatus.Failed)
            {
                Console.WriteLine("[TearDown] Test failed - capturing failure screenshot");
                await ScreenshotHelper.CaptureAsync(Page, "Failure");
                Console.WriteLine("[TearDown] Failure screenshot captured");
            }

            // Stop tracing
            if (Context != null)
            {
                var tracePath = Path.Combine(
                    ExecutionContext.RunFolder,
                    "Traces",
                    $"trace_{DateTime.Now:yyyyMMdd_HHmmss}.zip");

                await Context.Tracing.StopAsync(new TracingStopOptions { Path = tracePath });
                Console.WriteLine($"[TearDown] Trace saved: {tracePath}");
            }

            // Close browser and context
            if (Browser != null)
            {
                await Browser.CloseAsync();
                Console.WriteLine("[TearDown] Browser closed");
            }

            if (Context != null)
            {
                await Context.CloseAsync();
                Console.WriteLine("[TearDown] Context closed");
            }

            Console.WriteLine($"=== Test TearDown Completed ===\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TearDown] ERROR during cleanup: {ex.Message}");
            Console.WriteLine($"[TearDown] Stack trace: {ex.StackTrace}");
            // Don't rethrow as TearDown errors shouldn't fail the test report
        }
    }

    /// <summary>
    /// Executes an action with retry logic
    /// </summary>
    protected async Task<T> RetryAsync<T>(Func<Task<T>> action, string actionName)
    {
        Exception? lastException = null;

        for (int attempt = 1; attempt <= RetryCount; attempt++)
        {
            try
            {
                Console.WriteLine($"[Retry] {actionName} - Attempt {attempt}/{RetryCount}");
                return await action();
            }
            catch (Exception ex)
            {
                lastException = ex;
                Console.WriteLine($"[Retry] {actionName} failed on attempt {attempt}: {ex.Message}");

                if (attempt < RetryCount)
                {
                    await Task.Delay(RetryDelayMs);
                    Console.WriteLine($"[Retry] Waiting {RetryDelayMs}ms before retry...");
                }
            }
        }

        throw new InvalidOperationException(
            $"Action '{actionName}' failed after {RetryCount} attempts", lastException);
    }

    /// <summary>
    /// Executes an action with retry logic
    /// </summary>
    protected async Task RetryAsync(Func<Task> action, string actionName)
    {
        Exception? lastException = null;

        for (int attempt = 1; attempt <= RetryCount; attempt++)
        {
            try
            {
                Console.WriteLine($"[Retry] {actionName} - Attempt {attempt}/{RetryCount}");
                await action();
                return;
            }
            catch (Exception ex)
            {
                lastException = ex;
                Console.WriteLine($"[Retry] {actionName} failed on attempt {attempt}: {ex.Message}");

                if (attempt < RetryCount)
                {
                    await Task.Delay(RetryDelayMs);
                    Console.WriteLine($"[Retry] Waiting {RetryDelayMs}ms before retry...");
                }
            }
        }

        throw new InvalidOperationException(
            $"Action '{actionName}' failed after {RetryCount} attempts", lastException);
    }
}
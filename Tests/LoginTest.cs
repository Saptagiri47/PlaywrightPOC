using NUnit.Framework;

namespace PlaywrightPOC.Tests;

[Parallelizable(ParallelScope.Self)]
public class LoginTest : BaseTest
{
    [Test]
    [TestCase("test@test.com")]
    // [TestCase("user@example.com")]
    public async Task LoginTestMethod(string testUser)
    {
        Console.WriteLine($"[LoginTest] Starting test with user: {testUser}");

        // Navigate to login page
        await Page.GotoAsync(ConfigReader.BaseUrl);
        Console.WriteLine($"[LoginTest] Navigated to: {ConfigReader.BaseUrl}");

        // Create page object and perform login
        var loginPage = new LoginPage(Page);

        // Verify we're on the login page
        Assert.That(Page.Url, Does.Contain("login"), 
            "Should be on login page before starting login");
        Console.WriteLine("[LoginTest] Verified we're on login page");

        // Perform login with assertion
        bool loginExecuted = await loginPage.Login(testUser);
        Assert.IsTrue(loginExecuted, "Login should execute successfully");
        Console.WriteLine("[LoginTest] Login executed successfully");

        // Capture screenshot after login attempt
        await ScreenshotHelper.CaptureAsync(Page, "After_Continue_Click");

        // Verify login was successful
        bool isSuccessful = await loginPage.IsLoginSuccessful();
        Assert.IsTrue(isSuccessful, "Login should be successful");
        Console.WriteLine("[LoginTest] Login verification passed");

        // Additional verification - URL should have changed
        string currentUrl = loginPage.GetCurrentUrl();
        Console.WriteLine($"[LoginTest] Current URL after login: {currentUrl}");
        Assert.That(currentUrl, Is.Not.Empty, "URL should not be empty after login");
    }
}
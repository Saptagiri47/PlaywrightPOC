using NUnit.Framework;

namespace PlaywrightPOC.Tests;

/// <summary>
/// Data-driven login tests that run with multiple datasets
/// Demonstrates scalable test approach with different user types and credentials
/// </summary>
[Parallelizable(ParallelScope.Self)]
public class DataDrivenLoginTests : BaseTest
{
    [Test]
    [TestCaseSource(typeof(TestDataProvider), nameof(TestDataProvider.ValidLoginCredentials))]
    public async Task LoginTest_WithValidCredentials(string email)
    {
        Console.WriteLine($"\n[DataDrivenLoginTests] Testing login with email: {email}");

        try
        {
            // Navigate to login page
            await RetryAsync(
                async () => await Page.GotoAsync(ConfigReader.BaseUrl),
                "Navigate to login page");

            Assert.That(Page.Url, Does.Contain("login"), 
                "Should be on login page before starting login");

            // Perform login
            var loginPage = new LoginPage(Page);
            
            bool loginExecuted = await RetryAsync(
                async () => await loginPage.Login(email),
                $"Login with {email}");

            Assert.IsTrue(loginExecuted, "Login should execute successfully");

            // Capture screenshot
            await ScreenshotHelper.CaptureAsync(Page, $"Login_Success_{email.Split('@')[0]}");

            // Verify login was successful
            bool isSuccessful = await loginPage.IsLoginSuccessful();
            Assert.IsTrue(isSuccessful, "Login should be successful");

            Console.WriteLine($"[DataDrivenLoginTests] Login successful for: {email}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataDrivenLoginTests] Test failed for {email}: {ex.Message}");
            throw;
        }
    }

    [Test]
    [TestCaseSource(typeof(TestDataProvider), nameof(TestDataProvider.EdgeCaseLoginCredentials))]
    public async Task LoginTest_WithEdgeCaseCredentials(string email)
    {
        Console.WriteLine($"\n[DataDrivenLoginTests] Testing edge case with email: {email}");

        try
        {
            await Page.GotoAsync(ConfigReader.BaseUrl);

            var loginPage = new LoginPage(Page);
            
            // Edge cases should still be fillable in the form
            bool loginExecuted = await loginPage.Login(email);
            Assert.IsTrue(loginExecuted, "Login form should accept edge case emails");

            await ScreenshotHelper.CaptureAsync(Page, $"EdgeCase_{email.Split('@')[0]}");

            Console.WriteLine($"[DataDrivenLoginTests] Edge case test passed for: {email}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataDrivenLoginTests] Edge case test failed for {email}: {ex.Message}");
            throw;
        }
    }

    [Test]
    [TestCaseSource(typeof(TestDataProvider), nameof(TestDataProvider.UserProfiles))]
    public async Task LoginTest_WithUserProfiles(UserProfile userProfile)
    {
        Console.WriteLine($"\n[DataDrivenLoginTests] Testing login for user profile: {userProfile}");

        try
        {
            await Page.GotoAsync(ConfigReader.BaseUrl);
            Assert.That(Page.Url, Does.Contain("login"));

            var loginPage = new LoginPage(Page);
            
            await loginPage.Login(userProfile.Email);

            await ScreenshotHelper.CaptureAsync(Page, $"UserRole_{userProfile.Role}");

            Console.WriteLine($"[DataDrivenLoginTests] Login test passed for: {userProfile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataDrivenLoginTests] Test failed for profile {userProfile}: {ex.Message}");
            throw;
        }
    }
}

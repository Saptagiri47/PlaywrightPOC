using Microsoft.Playwright;

public class LoginPage
{
    private readonly IPage _page;
    private const int TimeoutMs = 10000;

    // Locators
    private ILocator UsernameField => _page.GetByPlaceholder("Username or Email");
    private ILocator ContinueButton => _page.Locator("#login_password_continue");
    private ILocator LoginHeader => _page.Locator("h1");

    public LoginPage(IPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Enters username/email and clicks continue button with proper waits and error handling
    /// </summary>
    public async Task<bool> Login(string user)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(user))
                throw new ArgumentException("Username cannot be null or empty", nameof(user));

            Console.WriteLine($"[LoginPage] Starting login with user: {user}");

            // Wait for username field to be visible before interacting
            await UsernameField.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = TimeoutMs });
            Console.WriteLine("[LoginPage] Username field is visible");

            // Fill username with error handling
            await UsernameField.FillAsync(user);
            Console.WriteLine($"[LoginPage] Filled username field with: {user}");

            // Verify the value was entered correctly
            var enteredValue = await UsernameField.InputValueAsync();
            if (enteredValue != user)
                throw new InvalidOperationException($"Username field value mismatch. Expected: {user}, Got: {enteredValue}");

            // Wait for continue button to be clickable
            await ContinueButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = TimeoutMs });
            Console.WriteLine("[LoginPage] Continue button is visible");

            // Click continue button
            await ContinueButton.ClickAsync();
            Console.WriteLine("[LoginPage] Clicked continue button");

            // Wait for navigation/page transition instead of hard wait
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Console.WriteLine("[LoginPage] Page navigation completed (NetworkIdle)");

            return true;
        }
        catch (PlaywrightException ex)
        {
            Console.WriteLine($"[LoginPage] Playwright error during login: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LoginPage] Unexpected error during login: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Verifies that login was successful by checking for specific elements
    /// </summary>
    public async Task<bool> IsLoginSuccessful()
    {
        try
        {
            // Check if we're still on login page or moved forward
            // This can be customized based on actual application behavior
            var isUsernameFieldVisible = await UsernameField.IsVisibleAsync();
            
            if (!isUsernameFieldVisible)
            {
                Console.WriteLine("[LoginPage] Login successful - username field no longer visible");
                return true;
            }

            Console.WriteLine("[LoginPage] Login may have failed - still on login page");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LoginPage] Error checking login status: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Gets the current page URL
    /// </summary>
    public string GetCurrentUrl() => _page.Url;
}
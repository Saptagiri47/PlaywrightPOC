using Microsoft.Playwright;

/// <summary>
/// Page object for Upwork home/dashboard page
/// Demonstrates scaling page objects beyond login
/// </summary>
public class HomePage
{
    private readonly IPage _page;
    private const int TimeoutMs = 10000;

    // Locators
    private ILocator UserProfileMenu => _page.Locator("[data-qa='avatar-menu']");
    private ILocator LogoutButton => _page.Locator("button:has-text('Logout')");
    private ILocator PageTitle => _page.Locator("h1");

    public HomePage(IPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Verifies that user is logged in and on the home page
    /// </summary>
    public async Task<bool> IsUserLoggedIn()
    {
        try
        {
            Console.WriteLine("[HomePage] Checking if user is logged in");
            
            // Check if profile menu is visible (indicator of logged-in state)
            var isVisible = await UserProfileMenu.IsVisibleAsync();
            
            if (isVisible)
            {
                Console.WriteLine("[HomePage] User is logged in - profile menu visible");
                return true;
            }

            Console.WriteLine("[HomePage] User is not logged in - profile menu not visible");
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HomePage] Error checking login status: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Gets the page title
    /// </summary>
    public async Task<string> GetPageTitle()
    {
        try
        {
            await PageTitle.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });

            var title = await PageTitle.TextContentAsync();
            Console.WriteLine($"[HomePage] Page title: {title}");
            return title ?? string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HomePage] Error getting page title: {ex.Message}");
            return string.Empty;
        }
    }

    /// <summary>
    /// Opens user profile menu
    /// </summary>
    public async Task OpenProfileMenu()
    {
        try
        {
            Console.WriteLine("[HomePage] Opening profile menu");
            await UserProfileMenu.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });
            await UserProfileMenu.ClickAsync();
            Console.WriteLine("[HomePage] Profile menu opened");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HomePage] Error opening profile menu: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Logs out the user
    /// </summary>
    public async Task Logout()
    {
        try
        {
            Console.WriteLine("[HomePage] Starting logout process");
            
            // Open profile menu first
            await OpenProfileMenu();
            
            // Click logout button
            await LogoutButton.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });
            await LogoutButton.ClickAsync();
            Console.WriteLine("[HomePage] Logout clicked");
            
            // Wait for redirect to login page
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Console.WriteLine("[HomePage] Logged out successfully");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HomePage] Error during logout: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Gets the current URL
    /// </summary>
    public string GetCurrentUrl() => _page.Url;

    /// <summary>
    /// Waits for page to fully load
    /// </summary>
    public async Task WaitForPageLoad()
    {
        try
        {
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Console.WriteLine("[HomePage] Page fully loaded");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[HomePage] Error waiting for page load: {ex.Message}");
            throw;
        }
    }
}

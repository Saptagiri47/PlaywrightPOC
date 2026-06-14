using Microsoft.Playwright;

/// <summary>
/// Page object for account security settings page
/// Demonstrates scaling page objects to different sections
/// </summary>
public class SecuritySettingsPage
{
    private readonly IPage _page;
    private const int TimeoutMs = 10000;

    // Locators
    private ILocator PageHeader => _page.Locator("h1, h2");
    private ILocator TwoFactorToggle => _page.Locator("[data-qa='two-factor-toggle']");
    private ILocator SaveButton => _page.Locator("button:has-text('Save'), button:has-text('Update')");
    private ILocator SuccessMessage => _page.Locator("[role='alert']:has-text('success'), .success-message");
    private ILocator BackButton => _page.Locator("button:has-text('Back'), [aria-label='Back']");

    public SecuritySettingsPage(IPage page)
    {
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Checks if page is loaded
    /// </summary>
    public async Task<bool> IsPageLoaded()
    {
        try
        {
            Console.WriteLine("[SecuritySettingsPage] Checking if page is loaded");
            
            await PageHeader.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });
            
            Console.WriteLine("[SecuritySettingsPage] Page loaded successfully");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SecuritySettingsPage] Page load check failed: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Gets the page header text
    /// </summary>
    public async Task<string> GetPageHeader()
    {
        try
        {
            var header = await PageHeader.TextContentAsync();
            Console.WriteLine($"[SecuritySettingsPage] Page header: {header}");
            return header ?? string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SecuritySettingsPage] Error getting header: {ex.Message}");
            return string.Empty;
        }
    }

    /// <summary>
    /// Toggles two-factor authentication
    /// </summary>
    public async Task Toggle2FA()
    {
        try
        {
            Console.WriteLine("[SecuritySettingsPage] Toggling 2FA");
            
            await TwoFactorToggle.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });
            
            await TwoFactorToggle.ClickAsync();
            Console.WriteLine("[SecuritySettingsPage] 2FA toggled");
            
            // Wait for any state change
            await _page.WaitForTimeoutAsync(500);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SecuritySettingsPage] Error toggling 2FA: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Saves security settings
    /// </summary>
    public async Task<bool> SaveSettings()
    {
        try
        {
            Console.WriteLine("[SecuritySettingsPage] Saving settings");
            
            await SaveButton.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });
            
            await SaveButton.ClickAsync();
            Console.WriteLine("[SecuritySettingsPage] Save button clicked");
            
            // Wait for success message or confirmation
            try
            {
                await SuccessMessage.WaitForAsync(new LocatorWaitForOptions 
                { 
                    State = WaitForSelectorState.Visible, 
                    Timeout = TimeoutMs 
                });
                Console.WriteLine("[SecuritySettingsPage] Settings saved successfully");
                return true;
            }
            catch
            {
                Console.WriteLine("[SecuritySettingsPage] No success message found, but save was attempted");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SecuritySettingsPage] Error saving settings: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Goes back to previous page
    /// </summary>
    public async Task GoBack()
    {
        try
        {
            Console.WriteLine("[SecuritySettingsPage] Going back");
            
            await BackButton.WaitForAsync(new LocatorWaitForOptions 
            { 
                State = WaitForSelectorState.Visible, 
                Timeout = TimeoutMs 
            });
            
            await BackButton.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Console.WriteLine("[SecuritySettingsPage] Navigated back");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[SecuritySettingsPage] Error going back: {ex.Message}");
            // Use browser back button as fallback
            await _page.GoBackAsync();
        }
    }

    /// <summary>
    /// Gets the current URL
    /// </summary>
    public string GetCurrentUrl() => _page.Url;
}

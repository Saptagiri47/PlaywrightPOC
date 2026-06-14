/// <summary>
/// Test data provider for data-driven tests
/// Centralizes test data and enables easy scaling to more scenarios
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// Valid login credentials for testing
    /// </summary>
    public static IEnumerable<string> ValidLoginCredentials()
    {
        yield return "test@test.com";
        yield return "user@example.com";
        yield return "qa@automation.com";
    }

    /// <summary>
    /// Invalid login credentials for negative testing
    /// </summary>
    public static IEnumerable<string> InvalidLoginCredentials()
    {
        yield return "";
        yield return " ";
        yield return "invalid";
    }

    /// <summary>
    /// Edge case login credentials
    /// </summary>
    public static IEnumerable<string> EdgeCaseLoginCredentials()
    {
        yield return "test+alias@test.com";
        yield return "user.name@example.co.uk";
        yield return "1234567890@test.com";
    }

    /// <summary>
    /// Browser types to test across
    /// </summary>
    public static IEnumerable<string> BrowserTypes()
    {
        yield return "Chromium";
        yield return "Firefox";
        yield return "WebKit";
    }

    /// <summary>
    /// Different environment URLs
    /// </summary>
    public static IEnumerable<TestEnvironment> TestEnvironments()
    {
        yield return new TestEnvironment 
        { 
            Name = "QA", 
            Url = "https://qa.upwork.com/ab/account-security/login",
            Headless = false
        };
        yield return new TestEnvironment 
        { 
            Name = "Staging", 
            Url = "https://staging.upwork.com/ab/account-security/login",
            Headless = false
        };
        yield return new TestEnvironment 
        { 
            Name = "Production", 
            Url = "https://www.upwork.com/ab/account-security/login",
            Headless = true
        };
    }

    /// <summary>
    /// Test user profiles with roles
    /// </summary>
    public static IEnumerable<UserProfile> UserProfiles()
    {
        yield return new UserProfile 
        { 
            Email = "freelancer@test.com", 
            Role = "Freelancer",
            HasTwoFA = false
        };
        yield return new UserProfile 
        { 
            Email = "client@test.com", 
            Role = "Client",
            HasTwoFA = true
        };
        yield return new UserProfile 
        { 
            Email = "admin@test.com", 
            Role = "Admin",
            HasTwoFA = true
        };
    }
}

/// <summary>
/// Test environment configuration
/// </summary>
public class TestEnvironment
{
    public string Name { get; set; }
    public string Url { get; set; }
    public bool Headless { get; set; }

    public override string ToString() => Name;
}

/// <summary>
/// User profile for testing
/// </summary>
public class UserProfile
{
    public string Email { get; set; }
    public string Role { get; set; }
    public bool HasTwoFA { get; set; }

    public override string ToString() => $"{Email} ({Role})";
}

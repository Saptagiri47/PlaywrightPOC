using Microsoft.Extensions.Configuration;

public static class ConfigReader
{
    private static readonly IConfigurationRoot _configuration;

    static ConfigReader()
    {
        _configuration =
            new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
    }

    public static string Environment =>
        _configuration["Environment"] ?? "QA";

    public static string BaseUrl =>
        _configuration["BaseUrl"] ?? "";

    public static string Browser =>
        _configuration["Browser"] ?? "Chromium";

    public static bool Headless =>
        _configuration.GetValue<bool>("Headless", false);

    public static int TimeoutSeconds =>
        _configuration.GetValue<int>("TimeoutSeconds", 30);

    public static bool EnableLogging =>
        _configuration.GetValue<bool>("EnableLogging", true);

    public static bool RecordVideo =>
        _configuration.GetValue<bool>("RecordVideo", false);

    public static bool RecordTrace =>
        _configuration.GetValue<bool>("RecordTrace", true);
}
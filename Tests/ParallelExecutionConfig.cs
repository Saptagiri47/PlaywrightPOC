using NUnit.Framework;

[assembly: Parallelizable(ParallelScope.Fixtures)]

namespace PlaywrightPOC.Tests;

/// <summary>
/// NUnit parallel execution configuration
/// Enables tests to run in parallel for faster execution
/// </summary>

/// <summary>
/// Parallel execution settings
/// Can be configured via NUnit configuration or environment variables
/// </summary>
public static class ParallelExecutionConfig
{
    /// <summary>
    /// Maximum degree of parallelism
    /// Set to number of CPU cores for optimal performance
    /// </summary>
    public static int MaxDegreeOfParallelism
    {
        get
        {
            var configValue = System.Environment.GetEnvironmentVariable("NUNIT_MAX_PARALLEL");
            if (int.TryParse(configValue, out var value))
            {
                return value;
            }
            // Default to number of processors
            return System.Environment.ProcessorCount;
        }
    }

    /// <summary>
    /// Example of how to configure parallel execution via environment variable:
    /// set NUNIT_MAX_PARALLEL=4
    /// 
    /// Or in NUnit configuration (nunit3-console.exe):
    /// nunit3-console.exe PlaywrightPOC.dll --workers=4
    /// </summary>
}

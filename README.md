# PlaywrightPOC - Automated Test Framework

A professional-grade test automation framework built with **Playwright**, **.NET 8.0**, and **NUnit**. This POC demonstrates best practices for web automation including page object modeling, data-driven testing, parallel execution, comprehensive logging, and custom reporting.

**Status:** ✅ Production-Ready Foundation | **Rating:** 7.5/10

---

## 📋 Table of Contents

- [Features](#-features)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Configuration](#-configuration)
- [Running Tests](#-running-tests)
- [Project Structure](#-project-structure)
- [Test Reports](#-test-reports)
- [Troubleshooting](#-troubleshooting)

---

## 🎯 Features

### Core Testing Capabilities
- ✅ **Page Object Model (POM)** - Clean, maintainable page objects (`LoginPage`, `HomePage`, `SecuritySettingsPage`)
- ✅ **Data-Driven Testing** - Multiple test datasets via `TestDataProvider`
- ✅ **Parameterized Tests** - `[TestCase]` and `[TestCaseSource]` for varied inputs
- ✅ **Parallel Execution** - Run tests concurrently using NUnit's parallelization
- ✅ **Retry Logic** - Automatic retry mechanism for flaky operations (3 attempts, 500ms delay)

### Reliability & Stability
- ✅ **Smart Waits** - Element-level waits instead of hard timeouts
- ✅ **Error Handling** - Comprehensive try-catch blocks with detailed logging
- ✅ **Full Video Recording** - Record test execution videos for debugging
- ✅ **Trace Artifacts** - Playwright traces with screenshots, snapshots, and sources
- ✅ **Failure Screenshots** - Automatic screenshots on test failure

### Reporting & Logging
- ✅ **Multi-Format Reports** - HTML, JSON, and CSV report generation
- ✅ **Detailed Console Logging** - Timestamp-based logs at every action
- ✅ **Execution Logs** - Separate text-based logs for each test run
- ✅ **Result Organization** - Timestamped test results folders

### Configuration & Flexibility
- ✅ **Environment Management** - QA, Staging, Production configurations
- ✅ **Headless/Headed Modes** - Switch between headless and headed browser execution
- ✅ **Configurable Timeouts** - Adjust timeouts via `appsettings.json`
- ✅ **Browser Configuration** - Ready for Chromium, Firefox, WebKit (extensible)
- ✅ **JSON Configuration** - Easy environment-based config management

---

## 📦 Prerequisites

### System Requirements
- **Operating System:** Windows 10+, macOS, or Linux
- **.NET Runtime:** .NET 8.0 or higher
- **RAM:** Minimum 4GB (8GB+ recommended for parallel testing)
- **Disk Space:** 2GB+ (for browsers and test artifacts)

### Installed Software

#### 1. Check .NET Version
```powershell
dotnet --version
# Expected: 8.0.422 or higher
```

#### 2. Visual Studio Code Extensions
Install from VS Code Extensions marketplace:
- **C# (powered by OmniSharp)** - C# language support
- **.NET Install Tool** - Manage .NET SDKs and runtimes

#### 3. Git (Optional, for version control)
```bash
git --version
```

---

## 🚀 Installation

### Step 1: Clone/Navigate to Project
```powershell
cd c:\Users\bhanu\workspace\PlaywrightPOC
```

### Step 2: Restore Dependencies
```powershell
dotnet restore
```
**Output:** Restores all NuGet packages from `PlaywrightPOC.csproj`

### Step 3: Install Playwright Browsers
```powershell
# Navigate to bin output directory
cd .\bin\Debug\net8.0\

# Install browsers (Chromium, Firefox, WebKit)
.\playwright.ps1 install

# To see what will be installed without installing
.\playwright.ps1 install --dry-run

# Return to project root
cd ..\..\..
```

### Step 4: Verify Installation
```powershell
# Check installed packages
dotnet list package

# Expected packages:
# - Microsoft.Playwright (1.60.0 or higher)
# - NUnit (3.14.0 or higher)
# - Microsoft.Extensions.Configuration (10.0.9)
# - Microsoft.Extensions.Configuration.Json (10.0.9)
# - Microsoft.Extensions.Configuration.Binder (10.0.9)
```

### Step 5: Build Project
```powershell
dotnet build

# Expected output: "Build succeeded"
# Note: 8 warnings about nullable properties are acceptable
```

---

## 🔧 Configuration

### appsettings.json
Located in project root: `appsettings.json`

```json
{
  "Environment": "QA",
  "BaseUrl": "https://www.upwork.com/ab/account-security/login",
  "Browser": "Chromium",
  "Headless": false,
  "TimeoutSeconds": 30,
  "EnableLogging": true,
  "RecordVideo": false,
  "RecordTrace": true
}
```

**Configuration Options:**

| Key | Type | Default | Description |
|-----|------|---------|-------------|
| `Environment` | string | QA | Target environment (QA/Staging/Production) |
| `BaseUrl` | string | `https://www.upwork.com/...` | Application URL to test |
| `Browser` | string | Chromium | Browser type (Chromium/Firefox/WebKit) |
| `Headless` | bool | false | Run in headless mode (no UI) |
| `TimeoutSeconds` | int | 30 | Default element wait timeout |
| `EnableLogging` | bool | true | Enable console logging |
| `RecordVideo` | bool | false | Record test execution videos |
| `RecordTrace` | bool | true | Record Playwright traces |

### Environment-Specific Configs (Future Enhancement)
Create separate config files:
```
appsettings.json          (default/local)
appsettings.QA.json       (QA environment)
appsettings.Staging.json  (Staging environment)
appsettings.Production.json (Production environment)
```

---

## 🧪 Running Tests

### Run All Tests
```powershell
dotnet test

# Expected: Tests execute and generate results in TestResults/ folder
```

### Run Specific Test Class
```powershell
dotnet test --filter "FullyQualifiedName~LoginTest"

# Or by class name
dotnet test --filter "ClassName=PlaywrightPOC.Tests.LoginTest"
```

### Run Tests with Category Filter
```powershell
# Smoke tests only
dotnet test --filter "Category=Smoke"

# Full regression tests
dotnet test --filter "Category=Regression"
```

### Run Tests in Parallel
```powershell
# Default: Uses available CPU cores
dotnet test

# Specify worker count (example: 4 workers)
dotnet test -- --workers=4
```

### Run with Verbose Output
```powershell
dotnet test --verbosity diagnostic
```

### Run Single Test Method
```powershell
dotnet test --filter "TestName=LoginTestMethod_WithValidCredentials"
```

---

## 📁 Project Structure

```
PlaywrightPOC/
├── Pages/                          # Page Object Models
│   ├── LoginPage.cs               # Login page interactions
│   ├── HomePage.cs                # Home/dashboard page
│   └── SecuritySettingsPage.cs    # Security settings page
│
├── Tests/                          # Test Classes
│   ├── LoginTest.cs               # Basic login tests
│   ├── DataDrivenLoginTests.cs    # Parameterized tests
│   └── ParallelExecutionConfig.cs # Parallel setup configuration
│
├── Utilities/                      # Helper Classes
│   ├── BaseTest.cs                # Base class with setup/teardown
│   ├── ConfigReader.cs            # Configuration management
│   ├── ExecutionContext.cs        # Test result folder structure
│   ├── ScreenshotHelper.cs        # Screenshot capture utility
│   ├── TestDataProvider.cs        # Test data management
│   └── CustomReporter.cs          # HTML/JSON/CSV reporting
│
├── appsettings.json               # Configuration file
├── PlaywrightPOC.csproj           # Project file with dependencies
├── README.md                       # This file
│
├── bin/Debug/net8.0/              # Compiled output
│   ├── PlaywrightPOC.dll
│   ├── appsettings.json           (auto-copied)
│   └── playwright.ps1             # Browser installation script
│
└── TestResults/                   # Test artifacts (auto-generated)
    └── Run_YYYYMMDD_HHMMSS/
        ├── Screenshots/           # Failure and progress screenshots
        ├── Videos/                # Test execution videos
        ├── Traces/                # Playwright traces (.zip)
        ├── Reports/               # Generated reports (HTML/JSON/CSV)
        └── ExecutionLog.txt       # Detailed execution log
```

---

## 📊 Test Reports

Reports are automatically generated in `TestResults/Run_[timestamp]/Reports/`

### HTML Report
- **File:** `TestReport.html`
- **Format:** Color-coded table with pass/fail/skip status
- **View:** Open in any web browser
- **Contains:** Summary, individual test results, duration, error messages

### JSON Report
- **File:** `TestReport.json`
- **Format:** Structured JSON with summary and detailed results
- **Use Case:** CI/CD integration, automated processing
- **Contains:** Success rate, test timings, error details

### CSV Report
- **File:** `TestReport.csv`
- **Format:** Spreadsheet-compatible comma-separated values
- **Import:** Excel, Google Sheets, data analysis tools
- **Contains:** Test name, status, duration, error message

### Execution Log
- **File:** `ExecutionLog.txt`
- **Format:** Timestamped plain text log
- **Contains:** All console output during test execution

### Artifacts
- **Screenshots:** Captured on failure and explicitly during test
- **Videos:** Full test execution videos (if `RecordVideo: true`)
- **Traces:** Playwright traces with interactive debugging info

---

## 🧩 Test Classes Overview

### LoginTest.cs
Basic login flow with multiple test cases (data-driven)
```powershell
dotnet test --filter "ClassName=PlaywrightPOC.Tests.LoginTest"
```
**Test Methods:**
- `LoginTestMethod` - Parameterized with valid credentials

### DataDrivenLoginTests.cs
Comprehensive data-driven tests with edge cases and user profiles
```powershell
dotnet test --filter "ClassName=PlaywrightPOC.Tests.DataDrivenLoginTests"
```
**Test Methods:**
- `LoginTest_WithValidCredentials` - Multiple valid email scenarios
- `LoginTest_WithEdgeCaseCredentials` - Special characters, formats
- `LoginTest_WithUserProfiles` - Different user roles (Freelancer, Client, Admin)

---

## 🔧 Building & Cleaning

### Build Project
```powershell
dotnet build

# With minimal output
dotnet build --nologo

# Release configuration
dotnet build --configuration Release
```

### Clean Build Artifacts
```powershell
# Quick clean
dotnet clean

# Complete clean (removes bin and obj)
dotnet clean
rmdir /s /q bin
rmdir /s /q obj

# Restore and rebuild
dotnet restore
dotnet build
```

---

## 📦 Dependencies

### Core Testing
- **Microsoft.Playwright** (1.60.0) - Browser automation framework
- **NUnit** (3.14.0) - Unit testing framework
- **NUnit3TestAdapter** (4.5.0) - Test discovery and execution
- **Microsoft.NET.Test.Sdk** (17.8.0) - Test SDK

### Configuration
- **Microsoft.Extensions.Configuration** (10.0.9) - Configuration system
- **Microsoft.Extensions.Configuration.Json** (10.0.9) - JSON config provider
- **Microsoft.Extensions.Configuration.Binder** (10.0.9) - POCO binding

### Code Quality
- **coverlet.collector** (6.0.0) - Code coverage measurement
- **NUnit.Analyzers** (3.9.0) - NUnit code analysis

---

## 🐛 Troubleshooting

### Issue: Playwright Browsers Not Installed
```
Error: Playwright executable not found
```
**Solution:**
```powershell
cd bin\Debug\net8.0
.\playwright.ps1 install
cd ..\..\..
dotnet test
```

### Issue: "appsettings.json" Not Found
```
Error: The configuration file 'appsettings.json' was not found
```
**Solution:**
- File is auto-copied to `bin\Debug\net8.0\` by the build process
- Ensure `PlaywrightPOC.csproj` has the copy directive:
```xml
<ItemGroup>
  <None Update="appsettings.json">
    <CopyToOutputDirectory>Always</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

### Issue: Tests Timeout
```
Error: Waiting for locator failed: Test timed out
```
**Solution:**
1. Increase `TimeoutSeconds` in `appsettings.json`
2. Check internet connectivity
3. Verify `BaseUrl` is accessible
4. Run in non-headless mode: `"Headless": false`

### Issue: Port Already in Use (if using BrowserServer)
```
Error: Port 3000 is already in use
```
**Solution:**
```powershell
# Kill process on port 3000 (Windows)
netstat -ano | findstr :3000
taskkill /PID [PID] /F

# Or restart machine
```

### Issue: Compilation Warnings (CS8618)
```
Warning: Non-nullable property must contain a non-null value
```
**Status:** ⚠️ Acceptable for POC
- These are from `TestDataProvider` and `CustomReporter` classes
- Properties are set via object initializers at runtime
- Can be fixed by making properties nullable (`?`) if needed

### Issue: Permission Denied (Windows PowerShell)
```
Error: File cannot be loaded because running scripts is disabled
```
**Solution:**
```powershell
# Check execution policy
Get-ExecutionPolicy

# Allow scripts (run as Administrator)
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Issue: .NET SDK Not Found
```
Error: It was not possible to find any compatible framework version
```
**Solution:**
```powershell
# Check installed .NET versions
dotnet --list-sdks

# Install .NET 8.0
# Visit: https://dotnet.microsoft.com/en-us/download/dotnet/8.0
```

---

## 📈 Next Steps / Enhancements

### Quick Wins (30 min)
- [ ] Add `[Category("Smoke")]` and `[Category("Regression")]` attributes
- [ ] Fix nullable property warnings
- [ ] Add GitHub Actions CI/CD workflow

### Medium-term (2-3 hours)
- [ ] Implement Allure or ExtentReports
- [ ] Add visual regression testing
- [ ] Add accessibility (WCAG) validation
- [ ] Create cross-browser test matrix

### Long-term (1+ day)
- [ ] Mobile/responsive testing via Playwright devices
- [ ] Performance benchmarking and trending
- [ ] Test data factory pattern
- [ ] Advanced error recovery strategies
- [ ] Selenium Grid integration (for distributed testing)

---

## 📚 Resources

### Official Documentation
- [Playwright .NET](https://playwright.dev/dotnet/)
- [NUnit Documentation](https://docs.nunit.org/)
- [Microsoft.Extensions.Configuration](https://docs.microsoft.com/en-us/dotnet/api/microsoft.extensions.configuration)

### Useful Commands
```powershell
# List all packages and versions
dotnet list package --include-transitive

# Check for package updates
dotnet list package --outdated

# Add a new package
dotnet add package [PackageName]

# Remove a package
dotnet remove package [PackageName]

# Publish for distribution
dotnet publish -c Release -o ./publish
```

---

## 📝 Quick Reference

| Task | Command |
|------|---------|
| Restore packages | `dotnet restore` |
| Build project | `dotnet build` |
| Run all tests | `dotnet test` |
| Run with verbosity | `dotnet test --verbosity diagnostic` |
| Clean artifacts | `dotnet clean` |
| Install browsers | `.\bin\Debug\net8.0\playwright.ps1 install` |
| Check .NET version | `dotnet --version` |
| List packages | `dotnet list package` |

---

## 🤝 Contributing

When adding new tests:
1. Create page object in `Pages/` folder
2. Inherit test class from `BaseTest`
3. Use `TestDataProvider` for test data
4. Add `[Parallelizable]` attribute
5. Follow naming convention: `[Feature]Test.cs`

---

## ✅ Checklist for First-Time Run

- [ ] .NET 8.0+ installed (`dotnet --version`)
- [ ] Project cloned/opened
- [ ] `dotnet restore` executed
- [ ] Playwright browsers installed (`.\bin\Debug\net8.0\playwright.ps1 install`)
- [ ] Project builds (`dotnet build`)
- [ ] Tests run (`dotnet test`)
- [ ] Reports generated in `TestResults/` folder

---

## 📞 Support & Issues

For issues or questions:
1. Check the **Troubleshooting** section above
2. Review Playwright documentation: https://playwright.dev/dotnet/
3. Check NUnit docs: https://docs.nunit.org/
4. Review test output in `TestResults/` folder

---

**Last Updated:** June 14, 2026  
**Framework Version:** Playwright 1.60.0 + .NET 8.0 + NUnit 3.14  
**Status:** ✅ Production-Ready POC | **Rating:** 7.5/10

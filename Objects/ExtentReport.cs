using System;
using System.IO;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

public class ExtentManager
{
    private static ExtentReports extent;

    public static ExtentReports GetReporter()
    {
        if (extent == null)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string reportDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            Directory.CreateDirectory(reportDirectory);

            string reportPath = Path.Combine(reportDirectory, $"ExtentReport_{timestamp}.html");
            var htmlReporter = new ExtentV3HtmlReporter(reportPath);

            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
            extent.AddSystemInfo("Host Name", Environment.MachineName);
            extent.AddSystemInfo("Environment", "Production");
            extent.AddSystemInfo("Username", Environment.UserName);
        }

        return extent;
    }
}
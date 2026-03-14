using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace RestfulBookerAutomation.Tests.Core
{
    public class DriverFactory
    {
        public static IWebDriver CreateDriver()
        {
            var options = new ChromeOptions();
            // options.AddArgument("--headless=new"); // For CI and typical test runs
            return new ChromeDriver(options);
        }
    }
}

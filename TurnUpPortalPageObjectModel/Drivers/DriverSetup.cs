using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using System;

namespace TurnUpPortalPageObjectModel.Drivers
{
    public static class DriverSetup
    {
        public static IWebDriver CreateDriver(string browser = "chrome")
        {
            IWebDriver driver;

            switch (browser.ToLower())
            {
                case "chrome":
                    ChromeOptions chromeOptions = new ChromeOptions();
                    chromeOptions.AddUserProfilePreference("profile.password_manager_leak_detection", false);
                    driver = new ChromeDriver(chromeOptions);
                    break;

                case "firefox":
                    driver = new FirefoxDriver();
                    break;

                case "edge":
                    driver = new EdgeDriver();
                    break;

                default:
                    throw new ArgumentException("Unsupported browser: " + browser);
            }

            // Maximize browser window
            driver.Manage().Window.Maximize();

            return driver;
        }
    }
}

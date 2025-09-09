using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurnUpPortalPageObjectModel.Utilities
{
    public class Wait
    {
        //generic function to wait for an element to be clickable
        public static void WaitForElementToBeClickable(IWebDriver driver, string locator, string locatorValue, string timeoutKey = "Medium")
        {
            int seconds = ConfigReader.GetTimeout(timeoutKey); // get from JSON
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));


            if (locator == "XPath")
            {
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(By.XPath(locatorValue)));
            }
            if(locator == "Id")
            {
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(By.Id(locatorValue)));
            }
            if(locator == "name")
            {
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(By.Name(locatorValue)));
            }
        }
        public static void WaitForElementToBeVisible(IWebDriver driver, string locator, string locatorValue, string timeoutKey = "Medium")
        {
            int seconds = ConfigReader.GetTimeout(timeoutKey); // get from JSON
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            if (locator == "XPath")
            {
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(By.XPath(locatorValue)));
            }
            if (locator == "Id")
            {
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(By.Id(locatorValue)));
            }
            if (locator == "name")
            {
                wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(By.Name(locatorValue)));
            }
        }
        public static void WaitForCondition(IWebDriver driver, Func<IWebDriver, bool> condition, string timeoutKey = "Medium")
        {
            int seconds = ConfigReader.GetTimeout(timeoutKey); // get from JSON
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(seconds));
            wait.Until(condition);
        }

    }
}

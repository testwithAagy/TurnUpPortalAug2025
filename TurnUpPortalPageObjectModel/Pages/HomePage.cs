using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurnUpPortalPageObjectModel.Utilities;

namespace TurnUpPortalPageObjectModel.Pages
{
    public class HomePage
    {
        public void NavigateToTMPage(IWebDriver driver) 
        {
            // Implement home page actions here
            IWebElement administrationTab = driver.FindElement(By.XPath("//a[contains(text(),'Administration')]"));
            administrationTab.Click();

            Wait.WaitForElementToBeClickable(driver, "XPath", "//a[text()='Time & Materials']", "Short");

            IWebElement timeAndMaterialTab = driver.FindElement(By.XPath("//a[text()='Time & Materials']"));
            timeAndMaterialTab.Click();
        }
    }
}

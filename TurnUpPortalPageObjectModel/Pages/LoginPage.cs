using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurnUpPortalPageObjectModel.Utilities;

namespace TurnUpPortalPageObjectModel.Pages
{
    public class LoginPage
    {
        public void LoginActions(IWebDriver driver) // Method to perform login actions
        {

            //Launch TurnUpPortal

            // Load JSON config
            ConfigReader.LoadConfig();

            string username = ConfigReader.GetValue("Credentials.Username");
            string password = ConfigReader.GetValue("Credentials.Password");
            string appUrl = ConfigReader.GetValue("AppUrl");

            // Navigate to the url
            driver.Navigate().GoToUrl(appUrl);

            // Enter username
            IWebElement usernameTextbox = driver.FindElement(By.Id("UserName"));
            usernameTextbox.SendKeys(username);

            // Enter password
            IWebElement passwordTextbox = driver.FindElement(By.Id("Password"));
            passwordTextbox.SendKeys(password);


            //Identify Login Button Click

            IWebElement loginButton = driver.FindElement(By.CssSelector("input[value='Log in']"));
            loginButton.Click();


            //Check if user has logged in successfully

            // Validate login using config username 

            IWebElement helloMessage = driver.FindElement(By.XPath($"//a[contains(text(),'Hello {username}!')]"));

            if (helloMessage.Text == $"Hello {username}!")
            {
                Console.WriteLine("User has logged in successfully, test passed.");
            }
            else
            {
                Console.WriteLine("User login failed, test failed.");
            }
        }
    }
}

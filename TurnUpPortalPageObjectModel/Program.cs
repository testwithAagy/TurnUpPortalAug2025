using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using TurnUpPortalPageObjectModel.Drivers;
using TurnUpPortalPageObjectModel.Pages;
internal class Program
{
    private static void Main(string[] args)
    {
        // Use DriverSetup to initialize browser
        using IWebDriver driver = DriverSetup.CreateDriver();


        //login page object initialization and definition
        LoginPage loginPageObj = new LoginPage();
        loginPageObj.LoginActions(driver);


        //Home page object initialization and definition
        HomePage homePageObj = new HomePage();
        homePageObj.NavigateToTMPage(driver);


        //TM page object initialization and definition
        TMPage tMPageObj = new TMPage();
        tMPageObj.CreateTimeRecord(driver);
        tMPageObj.EditTimeRecord(driver);
        tMPageObj.DeleteTimeRecord(driver);
      

    }
}
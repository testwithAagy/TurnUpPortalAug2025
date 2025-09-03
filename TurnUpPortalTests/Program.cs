using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;


public class Program
{
    public static void Main(string[] args)
    {


        //open ChromeBrowser and ignore the alert pop-up after login

        ChromeOptions options = new ChromeOptions();
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        IWebDriver driver = new ChromeDriver(options);

        //Launch TurnUpPortal

        driver.Navigate().GoToUrl("http://horse.industryconnect.io/");
        driver.Manage().Window.Maximize();


        //Identify UserName TextBox and enter valid UserName

        IWebElement usernameTextBox = driver.FindElement(By.Name("UserName"));
        usernameTextBox.SendKeys("hari");


        //Identify Password TextBox and enter valid PassWord

        IWebElement passwordTextBox = driver.FindElement(By.Id("Password"));
        passwordTextBox.SendKeys("123123");


        //Identify Login Button Click

        IWebElement loginButton = driver.FindElement(By.XPath("//input[@value='Log in']"));
        loginButton.Click();


        //Check if user has logged in successfully

        IWebElement helloHari = driver.FindElement(By.XPath("//a[contains(text(),'Hello hari!')]"));
        if (helloHari.Text == "Hello hari!")
        {
            Console.WriteLine("user has logged in successfully , test passed");
        }
        else
        {
            Console.WriteLine("user has not logged sucessfully,test failed");
        }


        //create Time and Material module


        //Navigate to time and material page 

        IWebElement administrationTab = driver.FindElement(By.XPath("//a[contains(text(),'Administration')]"));
        administrationTab.Click();
        IWebElement timeAndMaterialTab = driver.FindElement(By.XPath("//a[text()='Time & Materials']"));
        timeAndMaterialTab.Click();

        //click on create new button
        IWebElement createNewButton = driver.FindElement(By.XPath("//a[text()='Create New']"));
        createNewButton.Click();

        //Select time from drop down
        IWebElement typeCodeDropDown = driver.FindElement(By.XPath("//span[@class='k-input' and text()='Material']"));
        typeCodeDropDown.Click();
        
        IWebElement time = driver.FindElement(By.XPath("//li[@role='option' and text()='Time']"));
        time.Click();

        //Type code into codeTextBox
        IWebElement codeTextBox = driver.FindElement(By.Id("Code"));
        codeTextBox.SendKeys("TA-Programme");

        //Type description into the description Textbox
        IWebElement descriptionTextBox = driver.FindElement(By.Id("Description"));
        descriptionTextBox.SendKeys("This is a description");


        //Type price into price textbox
        IWebElement priceTagOverlapp = driver.FindElement(By.XPath("//input[@type='text' and contains(@class,'k-input')]"));
        priceTagOverlapp.Click();
        IWebElement priceTextBox = driver.FindElement(By.Id("Price"));
        priceTextBox.SendKeys("57");

        //Click on save button
        IWebElement saveButton = driver.FindElement(By.Id("SaveButton"));
        saveButton.Click();

        //Wait for the page to load after saving 
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(driver => driver.FindElements(By.XPath("//a[text()='Create New']")).Count > 0);

        //Check if the time record has been created successfully or not
        
        //Wait for the grid to load
        wait.Until(driver => driver.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0);

        //Search for the newly created record on all pages
        bool recordFound = false;
        bool editedRecordFound = false;
        try
        {
            //First check current page
            var records = driver.FindElements(By.XPath("//td[@role='gridcell'][contains(text(),'TA-Programme')]"));
            if (records.Count > 0)
            {
                recordFound = true;
                Console.WriteLine("new time record created successfully,test passed");
            }
            else
            {
                //If not found on current page, go to last page and check
                var lastPageButtons = driver.FindElements(By.XPath("//a[span[text()='Go to the last page']]"));
                if (lastPageButtons.Count > 0)
                {
                    Console.WriteLine("Record not found on current page, checking last page");
                    lastPageButtons[0].Click();
                    
                    //Wait for last page to load
                    wait.Until(driver => driver.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0);
                    
                    //Check last page for the record
                    records = driver.FindElements(By.XPath("//td[@role='gridcell'][contains(text(),'TA-Programme')]"));
                    if (records.Count > 0)
                    {
                        recordFound = true;
                        Console.WriteLine("new time record created successfully,test passed");
                    }
                }
            }
            
            if (!recordFound)
            {
                Console.WriteLine("new time record has not been created successfully, test failed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while searching for record: {ex.Message}");
            Console.WriteLine("new time record verification failed, test failed");
        }




        //Edit the created record 



        if (recordFound)
         {
             try
             {

                 //Find the edit button for the TA-Programme record
                 IWebElement editButton = driver.FindElement(By.XPath("//td[contains(text(),'TA-Programme')]/following-sibling::td/a[contains(@class,'k-grid-Edit')]"));
                 editButton.Click();

                 //Wait for edit page to load
                 wait.Until(driver => driver.FindElements(By.Id("Code")).Count > 0);

                 //Update the code field
                 IWebElement editCodeTextBox = driver.FindElement(By.Id("Code"));
                 editCodeTextBox.Clear();
                 editCodeTextBox.SendKeys("TA-ProgrammeEdited");

                 //Update the description field
                 IWebElement editDescriptionTextBox = driver.FindElement(By.Id("Description"));
                 editDescriptionTextBox.Clear();
                 editDescriptionTextBox.SendKeys("This is an edited description");
                 editDescriptionTextBox.SendKeys(Keys.Escape);
          

                //Update the price field
                IWebElement editPriceTagOverlapp = driver.FindElement(By.XPath("//input[@type='text' and contains(@class,'k-input')]"));
                editPriceTagOverlapp.Click();
                 
                IWebElement editPriceTextBox = driver.FindElement(By.Id("Price"));
                
                editPriceTextBox.Clear();
                editPriceTagOverlapp.Click();
                editPriceTextBox.SendKeys("27");
                
                //Click save button
                IWebElement editSaveButton = driver.FindElement(By.Id("SaveButton"));
                editSaveButton.Click();

                //Wait for the page to load after saving
                wait.Until(driver => driver.FindElements(By.XPath("//a[text()='Create New']")).Count > 0);


                 //Verify the record has been edited successfully
           
                 //Check current page first
                 var editedRecords = driver.FindElements(By.XPath("//td[@role='gridcell' and text()='TA-ProgrammeEdited']"));
                 if (editedRecords.Count > 0)
                 {
                     editedRecordFound = true;
                     Console.WriteLine("Record edited successfully, test passed");
                 }
                 else
                 {
                     //If not found on current page, check last page
                     var lastPageButtons = driver.FindElements(By.XPath("//span[@class='k-icon k-i-seek-e']"));
                     if (lastPageButtons.Count > 0)
                     {
                         Console.WriteLine("Edited record not found on current page, checking last page.");
                         lastPageButtons[0].Click();

                         //Wait for last page to load
                         wait.Until(driver => driver.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0);

                         //Check last page for the edited record
                         editedRecords = driver.FindElements(By.XPath("//td[@role='gridcell' and text()='TA-ProgrammeEdited']"));
                         if (editedRecords.Count > 0)
                         {
                             editedRecordFound = true;
                             Console.WriteLine("Record edited successfully, test passed");
                         }
                     }
                 }

                 if (!editedRecordFound)
                 {
                     Console.WriteLine("Record edit verification failed, test failed");
                     
                 }
             }
             catch (Exception ex)
             {
                 Console.WriteLine($"Error while editing record: {ex.Message}");
                 Console.WriteLine("Record edit failed, test failed");
             }
         }
         else
         {
             Console.WriteLine("Cannot edit record as it was not found during creation verification");
         }





        //Delete the edited record

        
        
        if (editedRecordFound)
        {
            try
            {

                //Find and click the delete button for the edited record
                IWebElement deleteButton = driver.FindElement(By.XPath("//td[@role='gridcell' and text()='TA-ProgrammeEdited']/following-sibling::td/a[contains(@class,'k-grid-Delete')]"));
                deleteButton.Click();

                //Handle delete confirmation alert
                wait.Until(driver => 
                {
                    try
                    {
                        driver.SwitchTo().Alert();
                        return true;
                    }
                    catch (NoAlertPresentException)
                    {
                        return false;
                    }
                });
                
                IAlert alert = driver.SwitchTo().Alert();
                alert.Accept(); // Click OK/Yes to confirm deletion

                //Wait for the page to refresh after deletion
                wait.Until(driver => driver.FindElements(By.XPath("//td[@role='gridcell' and text()='TA-ProgrammeEdited']")).Count == 0);

                //Verify the record has been deleted successfully
                var deletedRecords = driver.FindElements(By.XPath("//td[@role='gridcell' and text()='TA-ProgrammeEdited']"));
                if (deletedRecords.Count == 0)
                {
                    Console.WriteLine("Record deleted successfully, test passed");
                }
                else
                {
                    Console.WriteLine("Record deletion verification failed, test failed");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting record: {ex.Message}");
                Console.WriteLine("Record deletion failed, test failed");
            }
        }


        driver.Quit();
    }
}

        
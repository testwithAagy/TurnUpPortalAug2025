using OpenQA.Selenium;
using System;
using System.Diagnostics;
using TurnUpPortalPageObjectModel.Utilities;

namespace TurnUpPortalPageObjectModel.Pages
{
    public class TMPage
    {
        private bool recordFound = false;
        private bool editedRecordFound = false;

        public void CreateTimeRecord(IWebDriver driver)
        {
            string code = ConfigReader.GetValue("TimeRecord.Code");
            string description = ConfigReader.GetValue("TimeRecord.Description");
            string price = ConfigReader.GetValue("TimeRecord.Price");

            // Click on create new button
            IWebElement createNewButton = driver.FindElement(By.XPath("//a[text()='Create New']"));
            createNewButton.Click();

            // Select 'Time' from drop down
            IWebElement typeCodeDropDown = driver.FindElement(By.XPath("//span[@class='k-input' and text()='Material']"));
            typeCodeDropDown.Click();

            Wait.WaitForElementToBeClickable(driver, "XPath", "//input[@id='Code']", "Short");
            IWebElement timeOption = driver.FindElement(By.XPath("//li[@role='option' and text()='Time']"));
            timeOption.Click();

            

            // Fill Code, Description, Price

            driver.FindElement(By.Id("Code")).SendKeys(code);

            driver.FindElement(By.Id("Description")).SendKeys(description);

            IWebElement priceTagOverlapp = driver.FindElement(By.XPath("//input[@type='text' and contains(@class,'k-input')]"));
            priceTagOverlapp.Click();
            var priceField = driver.FindElement(By.Id("Price"));
            priceField.Click();
            priceField.SendKeys(price);

            // Click Save
            driver.FindElement(By.Id("SaveButton")).Click();

            // Wait for grid reload
            Wait.WaitForCondition(driver, d => d.FindElements(By.XPath("//a[text()='Create New']")).Count > 0, "Short");
            Wait.WaitForCondition(driver, d => d.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0, "Medium");

            // Verify record creation
            string recordXpath = string.Format("//td[@role='gridcell' and text()='{0}']", code);
            var lastPageButtons = driver.FindElements(By.XPath("//a[span[text()='Go to the last page']]"));
            if (lastPageButtons.Count > 0)
            {
                Console.WriteLine("Checking last page");
                lastPageButtons[0].Click();
                Wait.WaitForCondition(driver, d => d.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0, "Short");
            }

            var createdRecords = driver.FindElements(By.XPath(recordXpath));
            recordFound = createdRecords.Count > 0;

            Console.WriteLine(recordFound
                ? "New time record created successfully, test passed"
                : "New time record verification failed, test failed");
        }


        public void EditTimeRecord(IWebDriver driver)
        {
            if (!recordFound)
            {
                Console.WriteLine("Cannot edit record as it was not found during creation verification");
                return;
            }

            string originalCode = ConfigReader.GetValue("TimeRecord.Code");
            string editedCode = ConfigReader.GetValue("TimeRecord.EditedCode");
            string editedDescription = ConfigReader.GetValue("TimeRecord.EditedDescription");
            string editedPrice = ConfigReader.GetValue("TimeRecord.EditedPrice");
            

            try
            {
                // Click Edit button
                string editButtonXpath = $"//td[contains(text(),'{originalCode}')]/following-sibling::td/a[contains(@class,'k-grid-Edit')]";
                driver.FindElement(By.XPath(editButtonXpath)).Click();

                
                Wait.WaitForCondition(driver, d => d.FindElements(By.Id("Code")).Count > 0, "Medium");

                // Edit fields
                var codeField = driver.FindElement(By.Id("Code"));
                codeField.Clear();
                codeField.SendKeys(editedCode);

                var descField = driver.FindElement(By.Id("Description"));
                descField.Clear();
                descField.SendKeys(editedDescription);
                descField.SendKeys(Keys.Escape);

                IWebElement priceTagOverlapp = driver.FindElement(By.XPath("//input[@type='text' and contains(@class,'k-input')]"));
                priceTagOverlapp.Click();
                var priceField = driver.FindElement(By.Id("Price"));
                priceField.Clear();
                priceTagOverlapp.Click();             
                priceField.SendKeys(editedPrice);

                // Save edited record
                driver.FindElement(By.Id("SaveButton")).Click();

                // Wait for grid reload
                Wait.WaitForCondition(driver, d => d.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0, "Medium");

                // Verify edited record
                string editedRecordXpath = $"//td[@role='gridcell' and text()='{editedCode}']";
                var editedRecords = driver.FindElements(By.XPath(editedRecordXpath));

                if (editedRecords.Count > 0)
                {
                    editedRecordFound = true;
                    Console.WriteLine("Record edited successfully, test passed");
                }
                else
                {
                    // Check last page if not found
                    var lastPageButtons = driver.FindElements(By.XPath("//span[@class='k-icon k-i-seek-e']"));
                    if (lastPageButtons.Count > 0)
                    {
                        lastPageButtons[0].Click();
                        Wait.WaitForCondition(driver, d => d.FindElements(By.XPath("//td[@role='gridcell']")).Count > 0, "Medium");
                        editedRecords = driver.FindElements(By.XPath(editedRecordXpath));
                        editedRecordFound = editedRecords.Count > 0;
                        Console.WriteLine(editedRecordFound
                            ? "Record edited successfully on last page, test passed"
                            : "Edited record not found, test failed");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while editing record: {ex.Message}");
            }
        }

        public void DeleteTimeRecord(IWebDriver driver)
        {
            string editedCode = ConfigReader.GetValue("TimeRecord.EditedCode");

            if (!editedRecordFound)
            {
                Console.WriteLine("Cannot delete record as it was not edited successfully");
                return;
            }

            try
            {
                string deleteXpath = string.Format("//td[@role='gridcell' and text()='{0}']/following-sibling::td/a[contains(@class,'k-grid-Delete')]", editedCode);
                IWebElement deleteButton = driver.FindElement(By.XPath(deleteXpath));
                deleteButton.Click();

                // Wait for alert and accept
                Wait.WaitForCondition(driver, d =>
                {
                    try
                    {
                        d.SwitchTo().Alert();
                        return true;
                    }
                    catch (NoAlertPresentException)
                    {
                        return false;
                    }
                }, "Medium");

                IAlert alert = driver.SwitchTo().Alert();
                alert.Accept();

                // Wait for deletion verification
                string recordXpath = string.Format("//td[@role='gridcell' and text()='{0}']", editedCode);
                Wait.WaitForCondition(driver, d => d.FindElements(By.XPath(recordXpath)).Count == 0, "Medium");

                var deletedRecords = driver.FindElements(By.XPath(recordXpath));
                Console.WriteLine(deletedRecords.Count == 0
                    ? "Record deleted successfully, test passed"
                    : "Record deletion verification failed, test failed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting record: {ex.Message}");
                Console.WriteLine("Record deletion failed, test failed");
            }
        }
    }
}

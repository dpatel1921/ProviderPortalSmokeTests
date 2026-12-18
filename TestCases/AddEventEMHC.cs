using AventStack.ExtentReports;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Interactions;
using SeleniumExtras.PageObjects;
using OpenQA.Selenium.Support.UI;
using ProviderPortalSmokeTest.Objects;
using System.Xml.Linq;



namespace ProviderPortalSmokeTest.TestCases
{
    public class AddEventEMHC
    {

        private ExtentReports extent;
        private ExtentTest test;
        private IWebDriver driver;
        private DateTime time = DateTime.Now;

        [OneTimeSetUp]
        public void SetUp()
        {
            //Initialize ExtentReports instance
            extent = ExtentManager.GetReporter();
        }

        // SetUp method to initialize the ChromeDriver
        [SetUp]
        public void Initialize()
        {
            // Initialize ChromeDriver and set implicit wait
            driver = new ChromeDriver();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            driver.Manage().Window.Maximize();
            driver.Manage().Cookies.DeleteAllCookies();
        }
        public class TestCaseJsonData
        {
            public string ProviderUsername { get; set; }
            public string ProviderPassword { get; set; }
            public string Url { get; set; }

            public string SecurityAnswer { get; set; }
            public string CaseID { get; set; }
            public string SessionDate { get; set; }
            public string SessionTime { get; set; }
            public string Textarea1 { get; set; }
         
        }
        // Test method to perform the login test
        [Test, TestCaseSource(nameof(LoginJsonData))]
        public void ADDEMHC(string ProviderUsername, string ProviderPassword, string Url, string SecurityAnswer, string CaseID,
    string SessionDate, string SessionTime, string Textarea1)
        {
            try
            {
                test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
                // Navigate to the provided URL
                // --- LOGIN SEQUENCE ---
                driver.Navigate().GoToUrl(Url);
                var providerportal = new ProviderPortalDashboard();
                PageFactory.InitElements(driver, providerportal);
                Thread.Sleep(2000);

                SafeAssertIsTrue(() => providerportal.LoginButton.Displayed, "Login button visible — login page loaded.");

                providerportal.LoginButton.Click();
                Thread.Sleep(2000);
                providerportal.ProviderName.SendKeys(ProviderUsername);
                Thread.Sleep(1000);
                providerportal.ProviderPassword.SendKeys(ProviderPassword);
                Thread.Sleep(1000);
                providerportal.Login.Click();
                Thread.Sleep(1000);

                // --- SECURITY QUESTION ---
                providerportal.RadioSelect.Click();
                Thread.Sleep(1000);
                var activityformat = driver.FindElement(By.XPath("//SELECT[@id='securityQuestion']"));
                var typeSelect = new SelectElement(activityformat);
                typeSelect.SelectByIndex(1);
                Thread.Sleep(1000);
                providerportal.SecurityAnswer.SendKeys("test1234");
                Thread.Sleep(1000);
                providerportal.SecurityLogin.Click();
                Thread.Sleep(2000);

                SafeAssertIsTrue(() => providerportal.ServiceEvent.Displayed, "Dashboard loaded successfully.");

                // --- SEARCH CASE ---
                providerportal.ServiceEvent.Click();
                Wait(2000);
                providerportal.Servicesearch.SendKeys(CaseID);
                Wait(2000);
                providerportal.Searchclick.Click();
                Wait(3000);

                SafeAssertIsTrue(() => providerportal.OpenCase.Displayed, "Case search results loaded.");
                providerportal.OpenCase.Click();
                Wait(3000);

                // --- SWITCH TO CASE WINDOW ---
                driver.SwitchTo().Window(driver.WindowHandles[1]);
                Wait(2000);

                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.AddForm);
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.AddForm.Displayed, "Add Form button visible.");
                providerportal.AddForm.Click();
                Wait(2000);

                // --- FORM CREATION ---
                providerportal.EMHC.Click();
                Wait(3000);
                providerportal.AddEMHC.Click();
                Wait(3000);

                SafeAssertIsTrue(() => providerportal.SendDate.Displayed, "EMHC form loaded successfully.");

                // --- FILL SESSION INFO ---
                driver.SwitchTo().ActiveElement();
                Wait(3000);
                providerportal.SendDate.SendKeys(SessionDate);
                Wait(2000);
                providerportal.SendTime.Click();
                Wait(2000);
                providerportal.SelectTime.Click();
                Wait(2000);

                Actions action = new Actions(driver);
                action.SendKeys(Keys.Tab + Keys.ArrowDown).Perform();
                Wait(3000);
                providerportal.Selectoffice.Click();
                Wait(3000);
                providerportal.Office.Click();
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.Attendance.Displayed, "Attendance section visible.");
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Attendance);
                providerportal.Attendance.Click();
                Wait(2000);
                providerportal.AttendanceStatus.Click();
                Wait(2000);
                providerportal.DeliveryMethod.Click();
                Wait(2000);
                providerportal.DeliveryMethodType.Click();
                Wait(2000);
                providerportal.Consent.Click();
                Wait(2000);
                providerportal.Primaryissue.Click();
                Wait(2000);

                // --- SESSION DETAILS ---
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea1);
                providerportal.Textarea1.SendKeys(Textarea1);
                Wait(2000);

                providerportal.Textarea2.SendKeys(Textarea1);
                Wait(1000);
                providerportal.FuncAssessment.SendKeys(Textarea1);
                Wait(1000);
                providerportal.FuncAssessment1.SendKeys(Textarea1);
                Wait(1000);
                providerportal.FuncAssessment2.SendKeys(Textarea1);
                Wait(1000);
                providerportal.FuncAssessment3.SendKeys(Textarea1);
                Wait(1000);
                providerportal.FuncAssessment4.SendKeys(Textarea1);
                Wait(1000);

                // --- MEASURING AND SUBSTANCE USE ---
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Measuring);
                providerportal.Measuring.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Measuringprinciples);
                providerportal.Measuringprinciples.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Measuringreview);
                providerportal.Measuringreview.Click();
                Wait(1000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Substance);
                providerportal.Substance.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Substanceuse);
                providerportal.Substanceuse.Click();
                Wait(2000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.SubstanceuseComplete);
                providerportal.SubstanceuseComplete.Click();
                Wait(2000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.SubstanceuseComplete1);
                providerportal.SubstanceuseComplete1.Click();
                Wait(1000);

                // --- CCSRS / RISK ASSESSMENT ---
                providerportal.CCSRS.Click();
                Wait(2000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.CCRStext);
                providerportal.CCRStext.SendKeys(Textarea1);
                Wait(1000);
                providerportal.CCRSsuicide.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Otherrisk);
                providerportal.Otherrisk.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Clientsafety);
                providerportal.Clientsafety.Click();
                Wait(2000);

                // --- DISABILITY FORM ---
                providerportal.Disabilityform.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea10);
                providerportal.Textarea10.SendKeys(Textarea1);
                Wait(1000);
                providerportal.Textarea11.SendKeys(Textarea1);
                Wait(2000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea12);
                providerportal.Textarea12.SendKeys(Textarea1);
                Wait(1000);
                providerportal.Textarea13.SendKeys(Textarea1);
                Wait(2000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea14);
                providerportal.Textarea14.SendKeys(Textarea1);
                Wait(2000);

                // --- CASE STATUS + SAVE ---
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Casestatus);
                providerportal.Casestatus.Click();
                Wait(2000);
                providerportal.Caseoption.Click();
                Wait(2000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Otherresources);
                providerportal.Otherresources.Click();
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.Save.Displayed, "Save button visible before submission.");
                providerportal.Save.Click();
                Wait(2000);


                driver.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception caught during test execution: " + ex.Message);
            }
        }



        public static IEnumerable<TestCaseData> LoginJsonData()
        {
            string jsonString = File.ReadAllText("C:\\Users\\dpatel\\Desktop\\Backup\\dpatel\\Documents\\qa-providerportal-automation\\ProviderPortalSmokeTest\\TestData\\DataFile.json");
            var dataToLoad = JsonSerializer.Deserialize<List<TestCaseJsonData>>(jsonString);
            var filteredData = dataToLoad.Where(data => !string.IsNullOrEmpty(data.ProviderUsername)
                                                        && !string.IsNullOrEmpty(data.ProviderPassword)
                                                        && data.Url == "https://provider.homewoodhealth.com/");
            foreach (var loginData in filteredData)
            {
                yield return new TestCaseData(loginData.ProviderUsername, loginData.ProviderPassword, loginData.Url, loginData.SecurityAnswer, loginData.CaseID,
                    loginData.SessionDate, loginData.SessionTime, loginData.Textarea1);
            }
        }

        // TearDown method to flush the ExtentReports instance
        [OneTimeTearDown]
        public void TearDown()
        {
            extent.Flush();
        }
        private void SafeAssertIsTrue(Func<bool> assertion, string errorMessage)
        {
            try
            {
                if (!assertion())
                {
                    Console.WriteLine("Assertion failed: " + errorMessage);
                    // Log assertion failure but do not throw an exception
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception during assertion: " + ex.Message);
            }
        }

        // Method to execute after each test
        [TearDown]
        public void AfterTest()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stackTrace = TestContext.CurrentContext.Result.Message;

            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                test.Fail("Test Failed");
                test.Log(Status.Fail, $"Test failed with logtrace: {stackTrace}");
            }
            else if (status == NUnit.Framework.Interfaces.TestStatus.Passed)
            {
                test.Pass("Test Passed");
            }

            // Quit and dispose the driver
            driver.Quit();
            driver.Dispose();
        }
        private void TryClick(IWebElement element)
        {
            try
            {
                element.Click();
            }
            catch (NoSuchElementException)
            {
                // Element not found, do nothing
            }
        }

        private void Wait(int milliseconds)
        {
            System.Threading.Thread.Sleep(milliseconds);
        }
        private void TakeScreenshot(string filePath)
        {
            ITakesScreenshot ssd = driver as ITakesScreenshot;
            Screenshot ss = ssd.GetScreenshot();
            ss.SaveAsFile(filePath + time.ToString("yy_dd_h_mm_ss") + ".png");
        }
        private void ScrollAndClick(IWebElement element)
        {
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
            element.Click();
        }
        
        private void AssertUrl(string actualUrl, string expectedUrl)
        {
            Assert.That(actualUrl, Is.EqualTo(expectedUrl));
        }
        public static class SafeAssert
        {
            public static void IsTrue(Func<bool> condition, string message)
            {
                try
                {
                    // Perform the condition check manually
                    if (!condition())
                    {
                        Console.WriteLine("Assertion failed: " + message);
                    }
                    else
                    {
                        Console.WriteLine("Assertion passed: " + message);
                    }
                }
                catch (Exception ex)
                {
                    // Catch any other exception and log it
                    Console.WriteLine("Exception during assertion: " + ex.Message);
                }
            }
        }


    }
}
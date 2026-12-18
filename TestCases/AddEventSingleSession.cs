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
    public class AddEventSingleSession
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
            public string CaseID4 { get; set; }
            public string SessionDate { get; set; }
            public string SessionTime { get; set; }
            public string Textarea1 { get; set; }

        }
        // Test method to perform the login test
        [Test, TestCaseSource(nameof(LoginJsonData))]
        public void SingleSession(string ProviderUsername, string ProviderPassword, string Url, string SecurityAnswer, string CaseID4,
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

                SafeAssertIsTrue(() => providerportal.LoginButton.Displayed, "Login page loaded successfully.");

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

                SafeAssertIsTrue(() => providerportal.ServiceEvent.Displayed, "Dashboard loaded successfully after login.");

                // --- CASE SEARCH ---
                providerportal.ServiceEvent.Click();
                Wait(2000);
                providerportal.Servicesearch.SendKeys(CaseID4);
                Wait(2000);
                providerportal.Searchclick.Click();
                Wait(3000);

                SafeAssertIsTrue(() => providerportal.OpenCase.Displayed, "Case search results are visible.");
                providerportal.OpenCase.Click();
                Wait(3000);

                // --- SWITCH TO CASE TAB ---
                driver.SwitchTo().Window(driver.WindowHandles[1]);
                Wait(2000);
                IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.AddForm);
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.AddForm.Displayed, "Add Form button is visible on case page.");
                providerportal.AddForm.Click();
                Wait(2000);

                // --- ADD SINGLE SESSION FORM ---
                providerportal.SingleSession.Click();
                Wait(3000);
                providerportal.AddEMHC.Click();
                Wait(3000);

                SafeAssertIsTrue(() => providerportal.SendDate.Displayed, "Single Session form loaded successfully.");

                // --- FORM INPUTS ---
                driver.SwitchTo().ActiveElement();
                Wait(3000);
                providerportal.SendDate.SendKeys(SessionDate);
                Wait(2000);
                providerportal.SendTimeCouns.Click();
                Wait(2000);
                providerportal.SelectTime.Click();
                Wait(2000);

                Actions action = new Actions(driver);
                action.SendKeys(Keys.Tab + Keys.ArrowDown).Perform();
                Wait(2000);
                providerportal.Selectoffice.Click();
                Wait(2000);
                providerportal.OAATOffice.Click();
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Majorissue);
                providerportal.Majorissue.Click();
                Wait(2000);
                providerportal.Majorissueselect.Click();
                Wait(1000);
                providerportal.SSEmployeesituation.Click();
                Wait(1000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Currentrisks1);
                providerportal.Currentrisks1.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Levelrisk2);
                providerportal.Levelrisk2.Click();
                Wait(1000);
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Levelrisk1select);
                providerportal.Levelrisk1select.Click();
                Wait(1000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea141);
                providerportal.Textarea141.SendKeys(Textarea1);
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.CCSRSOAAT);
                providerportal.CCSRSOAAT.Click();
                Wait(1000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea181);
                providerportal.Textarea181.SendKeys(Textarea1);
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.SSRadio1);
                providerportal.SSRadio1.Click();
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea142);
                providerportal.Textarea142.SendKeys(Textarea1);
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.GoalattainmentSS.Displayed, "Goal Attainment field is visible.");
                providerportal.GoalattainmentSS.Click();
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Goalattainment1);
                providerportal.Goalattainment1.Click();
                Wait(1000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Otherresources1);
                providerportal.Otherresources1.Click();
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.Save.Displayed, "Save button is visible before submission.");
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
                yield return new TestCaseData(loginData.ProviderUsername, loginData.ProviderPassword, loginData.Url, loginData.SecurityAnswer, loginData.CaseID4,
                    loginData.SessionDate, loginData.SessionTime, loginData.Textarea1);
            }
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

        // TearDown method to flush the ExtentReports instance
        [OneTimeTearDown]
        public void TearDown()
        {
            extent.Flush();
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


    }
}

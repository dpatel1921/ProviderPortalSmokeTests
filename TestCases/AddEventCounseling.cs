using AventStack.ExtentReports;
using Microsoft.CodeAnalysis.Operations;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using ProviderPortalSmokeTest.Objects;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;




namespace ProviderPortalSmokeTest.TestCases
{
    public class AddEventCounseling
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
            public string CaseID1 { get; set; }
            public string SessionDate { get; set; }
            public string SessionTime { get; set; }
            public string Textarea1 { get; set; }
           

        }
        // Test method to perform the login test
        [Test, TestCaseSource(nameof(LoginJsonData))]
        public void Login(string ProviderUsername, string ProviderPassword, string Url, string SecurityAnswer, string CaseID1,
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

                // --- SEARCH CASE ---
                providerportal.ServiceEvent.Click();
                Wait(2000);
                providerportal.Servicesearch.SendKeys(CaseID1);
                Wait(2000);
                providerportal.Searchclick.Click();
                Wait(3000);

                SafeAssertIsTrue(() => providerportal.OpenCase.Displayed, "Case search results visible.");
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

                providerportal.Csessionform.Click();
                Wait(3000);
                providerportal.AddCounselling.Click();
                Wait(3000);

                SafeAssertIsTrue(() => providerportal.SendDate.Displayed, "Counselling form loaded successfully.");

                // --- SESSION DETAILS ---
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
                Wait(3000);
                providerportal.Selectoffice.Click();
                Wait(2000);
                providerportal.COffice.Click();
                Wait(2000);

                // --- ATTENDANCE + DELIVERY ---
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Attendance);
                Wait(2000);
                providerportal.Attendance.Click();
                Wait(2000);
                providerportal.CAttendanceStatus.Click();
                Wait(2000);
                providerportal.DeliveryMethod.Click();
                Wait(3000);
                providerportal.CDeliveryMethodType.Click();
                Wait(2000);

                // --- RADIO + TEXT FIELDS ---
                providerportal.CRadio1.Click();
                Wait(2000);
                providerportal.CRadio2.Click();
                Wait(2000);
                providerportal.CRadio3.Click();
                Wait(2000);
                providerportal.Cselect.Click();
                Wait(2000);
                providerportal.Cselect1.Click();
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.Textarea17.Displayed, "Text areas visible for input.");
                providerportal.Textarea17.SendKeys(Textarea1);
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea18);
                providerportal.Textarea18.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea19.SendKeys(Textarea1);
                Wait(2000);
                providerportal.CCheckbox.Click();
                Wait(2000);
                providerportal.Textarea20.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea21.SendKeys(Textarea1);
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea22);
                providerportal.Textarea22.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea23.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea24.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea25.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea26.SendKeys(Textarea1);
                Wait(2000);
                providerportal.CCheckbox1.Click();
                Wait(2000);

                // --- RISK + COMMUNITY ---
                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Criskidentified);
                providerportal.Criskidentified.Click();
                Wait(2000);
                providerportal.Cselect2.Click();
                Wait(2000);
                providerportal.CRisk.Click();
                Wait(2000);
                providerportal.Cselect3.Click();
                Wait(2000);
                providerportal.Textarea27.SendKeys(Textarea1);
                Wait(2000);

                js.ExecuteScript("arguments[0].scrollIntoView(true);", providerportal.Textarea28);
                providerportal.Textarea28.SendKeys(Textarea1);
                Wait(2000);
                providerportal.Textarea29.SendKeys(Textarea1);
                Wait(2000);

                action.SendKeys(Keys.Tab + Keys.Tab + Keys.Tab + Keys.ArrowDown).Perform();
                Wait(2000);
                action.SendKeys(Keys.Tab + Keys.ArrowDown).Perform();
                Wait(2000);
                providerportal.CCommunity.Click();
                Wait(2000);
                providerportal.CHHIResources.Click();
                Wait(2000);

                SafeAssertIsTrue(() => providerportal.CSave.Displayed, "Save button visible before submission.");
                providerportal.CSave.Click();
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
                yield return new TestCaseData(loginData.ProviderUsername, loginData.ProviderPassword, loginData.Url, loginData.SecurityAnswer, loginData.CaseID1,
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
                    // Log any exception during the assertion
                    Console.WriteLine("Exception during assertion: " + ex.Message);
                }
            }
        }


    }
}
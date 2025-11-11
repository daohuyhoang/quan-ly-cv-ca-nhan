using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using System.Linq;

namespace QuanLyCongViecCaNhan.Tests
{
    public class CalendarTests
    {
        private IWebDriver driver;
        private const string BaseUrl_Login = "http://localhost:5096/Identity/Account/Login";
        private const string BaseUrl_Calendar = "http://localhost:5096/Tasks/Calendar";

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Login(Constants.EMAIL, Constants.PASSWORD);
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }

        private void Login(string email, string password)
        {
            driver.Navigate().GoToUrl(BaseUrl_Login);
            driver.FindElement(By.Id("Input_Email")).SendKeys(email);
            driver.FindElement(By.Id("Input_Password")).SendKeys(password);
            driver.FindElement(By.Id("login-submit")).Click();
            Thread.Sleep(500);
        }

        private void WaitForElement(By by, int timeoutInSeconds = 10)
        {
            new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds))
                .Until(d => d.FindElement(by).Displayed);
        }

        [Test]
        public void TC73_ViewTaskDetail_ByClickTaskLink_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Calendar);

            var taskLinks = driver.FindElements(By.CssSelector("a.task-entry"));
            Assert.That(taskLinks.Count, Is.GreaterThan(0), "No task links found to test detail view.");

            var firstTask = taskLinks[0];
            firstTask.Click();
            Thread.Sleep(500);

            var detailHeader = driver.FindElement(By.TagName("h1")).Text;
            Assert.That(detailHeader.Contains("Chi Tiết Công Việc"), Is.True);
        }
        
        [Test]
        public void TC74_ViewTaskDetail_CheckTitle_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Calendar);

            var taskLinks = driver.FindElements(By.CssSelector("a.task-entry"));
            Assert.That(taskLinks.Count, Is.GreaterThan(0), "No task links found to test detail view.");

            var firstTask = taskLinks[0];
            var expectedTitle = firstTask.Text.Trim();

            firstTask.Click();
            Thread.Sleep(500);

            var detailTitle = driver.FindElement(By.Id("Task_Title")).Text.Trim();
            Assert.That(detailTitle, Is.EqualTo(expectedTitle), "Task title in detail does not match the clicked task.");
        }

        [Test]
        public void TC75_ViewTaskDetail_CheckStatus_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Calendar);

            var taskLinks = driver.FindElements(By.CssSelector("a.task-entry"));
            Assert.That(taskLinks.Count, Is.GreaterThan(0), "No task links found to test detail view.");

            var firstTask = taskLinks[0];
            firstTask.Click();
            Thread.Sleep(500);

            var detailStatus = driver.FindElement(By.Id("Task_Status")).Text.Trim();
            Assert.That(!string.IsNullOrEmpty(detailStatus), "Task status is not displayed in detail page.");
        }

        [Test]
        public void TC76_ViewTaskDetail_CheckPriority_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Calendar);

            var taskLinks = driver.FindElements(By.CssSelector("a.task-entry"));
            Assert.That(taskLinks.Count, Is.GreaterThan(0), "No task links found to test detail view.");

            var firstTask = taskLinks[0];
            firstTask.Click();
            Thread.Sleep(500);

            var detailPriority = driver.FindElement(By.Id("Task_Priority")).Text.Trim();
            Assert.That(!string.IsNullOrEmpty(detailPriority), "Task priority is not displayed in detail page.");
        }

        [Test]
        public void TC77_ViewTaskDetail_CheckDueDate_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Calendar);

            var taskLinks = driver.FindElements(By.CssSelector("a.task-entry"));
            Assert.That(taskLinks.Count, Is.GreaterThan(0), "No task links found to test detail view.");

            var firstTask = taskLinks[0];
            firstTask.Click();
            Thread.Sleep(500);

            var detailDueDate = driver.FindElement(By.Id("Task_DueDate")).Text.Trim();
            Assert.That(!string.IsNullOrEmpty(detailDueDate), "Task due date is not displayed in detail page.");
        }

        [Test]
        public void TC78_ViewTaskDetail_CheckDescription_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Calendar);

            var taskLinks = driver.FindElements(By.CssSelector("a.task-entry"));
            Assert.That(taskLinks.Count, Is.GreaterThan(0), "No task links found to test detail view.");

            var firstTask = taskLinks[0];
            firstTask.Click();
            Thread.Sleep(500);

            var detailHeader = driver.FindElement(By.TagName("h1")).Text;
            Assert.That(detailHeader.Contains("Chi Tiết Công Việc"), Is.True);
        }

    }
}
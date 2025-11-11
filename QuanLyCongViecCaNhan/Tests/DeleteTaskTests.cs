using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace QuanLyCongViecCaNhan.Tests
{
    public class DeleteTaskTests
    {
        private IWebDriver driver;
        private const string BaseUrl_Login = "http://localhost:5096/Identity/Account/Login";
        private const string BaseUrl_TaskDelete = "http://localhost:5096/Tasks/Delete/";
        private const string BaseUrl_TaskList = "http://localhost:5096/Tasks";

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

        private string GetValidationMessage()
        {
            try
            {
                var messageElement = driver.FindElement(By.ClassName("alert"));
                return messageElement?.Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        [Test]
        public void TC56_DeleteTask_ValidTask_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskDelete + Constants.DeleteTaskId);
            driver.FindElement(By.CssSelector("button.btn.btn-danger")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được xóa thành công!"), Is.True);
        }

        [Test]
        public void TC57_DeleteTask_NonExistentTask_ShowsError()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskDelete + "9999");
            Thread.Sleep(500);

            var errorMessage = GetValidationMessage();
            Assert.That(errorMessage.Contains("Không tìm thấy công việc để xóa, hoặc bạn không có quyền truy cập."), Is.True);
        }

        [Test]
        public void TC58_DeleteTask_CancelDeletion_TaskRemains()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskDelete + (Constants.DeleteTaskId - 1).ToString());
            driver.FindElement(By.CssSelector("a.btn.btn-secondary")).Click();
            Thread.Sleep(500);

            driver.Navigate().GoToUrl(BaseUrl_TaskList);
            Assert.That(driver.PageSource.Contains("Task ID: " + (Constants.DeleteTaskId - 1)), Is.False);
        }

        [Test]
        public void TC59_DeleteTask_MultipleTasks_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskList);
            driver.FindElement(By.CssSelector("input[value='3']")).Click();
            driver.FindElement(By.CssSelector("input[value='4']")).Click();
            driver.FindElement(By.CssSelector("input[value='5']")).Click();
            driver.FindElement(By.Id("delete-selected")).Click();
            driver.FindElement(By.CssSelector("button.btn.btn-danger")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Các công việc đã được xóa thành công!"), Is.True);
            driver.Navigate().GoToUrl(BaseUrl_TaskList);
            Assert.That(driver.PageSource.Contains("Task ID: 3"), Is.False);
            Assert.That(driver.PageSource.Contains("Task ID: 4"), Is.False);
            Assert.That(driver.PageSource.Contains("Task ID: 5"), Is.False);
        }

        [Test]
        public void TC60_DeleteTask_CompletedTask_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskDelete + (Constants.DeleteTaskId - 1).ToString());
            driver.FindElement(By.CssSelector("button.btn.btn-danger")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được xóa thành công!"), Is.True);
      
        }
    }
}
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace QuanLyCongViecCaNhan.Tests
{
    public class SearchTaskTests
    {
        private IWebDriver driver;
        private const string BaseUrl_Login = "http://localhost:5096/Identity/Account/Login";
        private const string BaseUrl_Tasks = "http://localhost:5096/Tasks";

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
        public void TC61_SearchTask_ValidKeyword_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var searchInput = driver.FindElement(By.Id("SearchString"));
            searchInput.SendKeys("Hoàn thiện báo cáo");
            driver.FindElement(By.CssSelector("button.btn.btn-outline-secondary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Hoàn thiện báo cáo"), Is.True);
        }

        [Test]
        public void TC62_SearchTask_NonExistentKeyword_NoResults()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var searchInput = driver.FindElement(By.Id("SearchString"));
            searchInput.SendKeys("NonExistentTask123");
            driver.FindElement(By.CssSelector("button.btn.btn-outline-secondary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Không tìm thấy công việc nào phù hợp với tiêu chí tìm kiếm/lọc của bạn"), Is.True);
        }

        [Test]
        public void TC63_SearchTask_EmptyKeyword_ShowsError()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var searchInput = driver.FindElement(By.Id("SearchString"));
            searchInput.Clear();
            driver.FindElement(By.CssSelector("button.btn.btn-outline-secondary")).Click();
            Thread.Sleep(500);

            var validationMessage = GetValidationMessage();
            Assert.That(validationMessage.Contains("Vui lòng nhập từ khóa tìm kiếm"), Is.True);
        }

        [Test]
        public void TC64_SearchTask_SpecialCharacters_HandlesCorrectly()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var searchInput = driver.FindElement(By.Id("SearchString"));
            searchInput.SendKeys("@");
            driver.FindElement(By.CssSelector("button.btn.btn-outline-secondary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            var taskRows = driver.FindElements(By.CssSelector("table.table-striped tbody tr"));
            if (taskRows.Count > 0)
            {
                Assert.That(pageSource.Contains("@"), Is.True);
            }
            else
            {
                Assert.That(pageSource.Contains("Không tìm thấy công việc nào phù hợp với tiêu chí tìm kiếm/lọc của bạn"), Is.True);
            }
        }

        [Test]
        public void TC65_SearchTask_CaseInsensitive_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var searchInput = driver.FindElement(By.Id("SearchString"));
            searchInput.SendKeys("HOÀN THIỆN BÁO CÁO");
            driver.FindElement(By.CssSelector("button.btn.btn-outline-secondary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Hoàn thiện báo cáo"), Is.True);
        }

        [Test]
        public void TC66_SearchTask_PartialKeyword_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var searchInput = driver.FindElement(By.Id("SearchString"));
            searchInput.SendKeys("báo cáo");
            driver.FindElement(By.CssSelector("button.btn.btn-outline-secondary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Hoàn thiện báo cáo"), Is.True);
        }
    }
}
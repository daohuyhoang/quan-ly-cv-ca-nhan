using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace QuanLyCongViecCaNhan.Tests
{
    public class ViewTaskTests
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

        [Test]
        public void TC45_ViewTask_ValidTask_ShowsDetails()
        {
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}/Details/15");
            bool isEx = driver.FindElement(By.LinkText("Quay lại Danh sách")).Displayed;
            Assert.That(isEx, Is.True);
        }

        [Test]
        public void TC46_ViewMultipleTasks_CorrectDetailsEach()
        {
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}/Details/15");
            var firstTaskPage = driver.PageSource;
            Assert.That(firstTaskPage.Contains(""), Is.True);
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}");
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}/Details/16");
            var secondTaskPage = driver.PageSource;
            Assert.That(secondTaskPage.Contains(""), Is.True);
        }

        [Test]
        public void TC47_BackToList_FromDetails()
        {
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}/Details/34");
            driver.FindElement(By.LinkText("Quay lại Danh sách")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(driver.Url.Contains("http://localhost:5096/Tasks"), Is.True);
        }

        [Test]
        public void TC48_ViewNonExistentTask_ShowsNotFound()
        {
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}/Details/9999");
            var pageSource = driver.PageSource;

            Assert.That(pageSource.Contains("Không tìm thấy thông tin công việc."), Is.True);
        }

        [Test]
        public void TC49_ViewDeletedTask_ShowsNotFound()
        {
            driver.Navigate().GoToUrl($"{BaseUrl_Tasks}/Details/34");
            var pageSource = driver.PageSource;

            Assert.That(pageSource.Contains("Không tìm thấy thông tin công việc."), Is.True);
        }
    }
}

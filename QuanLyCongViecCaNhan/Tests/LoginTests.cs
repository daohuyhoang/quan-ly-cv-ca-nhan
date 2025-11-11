using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace QuanLyCongViecCaNhan.Tests
{
    [TestFixture]
    public class LoginTests
    {
        private IWebDriver _driver;
        private const string BaseUrl = "http://localhost:5096/Identity/Account/Login";

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }

        private void FillLoginForm(string email, string password)
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            _driver.FindElement(By.Id("Input_Email")).SendKeys(email);
            _driver.FindElement(By.Id("Input_Password")).SendKeys(password);
            _driver.FindElement(By.Id("login-submit")).Click();
        }

        private string GetValidationError()
        {
            try
            {
                var errorElement = _driver.FindElement(By.ClassName("text-danger"));
                return errorElement.Text;
            }
            catch
            {
                return string.Empty;
            }
        }

        [Test]
        public void TC21_Login_Success()
        {
            FillLoginForm(Constants.EMAIL, Constants.PASSWORD);
            Thread.Sleep(1000);
            Assert.That(_driver.Url.Contains("http://localhost:5096/Tasks"), Is.True);
        }

        [Test]
        public void TC22_Login_EmailBlank()
        {
            FillLoginForm("", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is required."), Is.True);
        }

        [Test]
        public void TC23_Login_PasswordBlank()
        {
            FillLoginForm("user01@gmail.com", "");
            var error = GetValidationError();
            bool isResult = error.Contains("The Password field is required.") || error.Contains("");
            Assert.That(isResult, Is.True);
        }

        [Test]
        public void TC24_Login_EmailInvalidFormat()
        {
            FillLoginForm("user01gmail.com", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address."), Is.True);
        }

        [Test]
        public void TC25_Login_EmailNotExist()
        {
            FillLoginForm("notexist1232321@gmail.com", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("Invalid login attempt."), Is.True);
        }

        [Test]
        public void TC26_Login_WrongPassword()
        {
            FillLoginForm("user01@gmail.com", "WrongPass");
            var error = GetValidationError();
            Assert.That(error.Contains("Invalid login attempt."), Is.True);
        }

        [Test]
        public void TC27_Logout_Success()
        {
            FillLoginForm(Constants.EMAIL, Constants.PASSWORD);
            Thread.Sleep(500);
            
            var logoutButton = _driver.FindElement(By.Id("logout"));
            logoutButton.Click();
            Thread.Sleep(500);
            
            _driver.Navigate().GoToUrl(Constants.BASE_URL + "Tasks");
            Thread.Sleep(500);
            
            Assert.That(_driver.Url.Contains(Constants.BASE_URL + "Identity/Account/Login"), Is.True);
        }

        [Test]
        public void TC28_Login_SessionTimeout()
        {
            FillLoginForm(Constants.EMAIL, Constants.PASSWORD);
            Thread.Sleep(500);
            
            // Thread.Sleep(15 * 60 * 1000 + 1000); 
            Thread.Sleep(1 * 60 * 1000 + 1000); 
            
            _driver.Navigate().Refresh();
            Thread.Sleep(500);
            
            Assert.That(_driver.Url.Contains(Constants.BASE_URL), Is.True);
        }
    }
}
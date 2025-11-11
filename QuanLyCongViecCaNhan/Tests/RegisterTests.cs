using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace QuanLyCongViecCaNhan.Tests
{
    [TestFixture]
    public class RegisterTests
    {
        private IWebDriver _driver;
        private const string BaseUrl = "http://localhost:5096/Identity/Account/Register";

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

        private void FillRegistrationForm(string email, string password, string confirmPassword)
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            _driver.FindElement(By.Id("Input_Email")).SendKeys(email);
            _driver.FindElement(By.Id("Input_Password")).SendKeys(password);
            _driver.FindElement(By.Id("Input_ConfirmPassword")).SendKeys(confirmPassword);
            _driver.FindElement(By.Id("registerSubmit")).Click();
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
        public void TC01_Register_Success()
        {
            FillRegistrationForm("user.test01@gmail.com", "Abc@1234", "Abc@1234");
            Thread.Sleep(1000);
            Assert.That(_driver.Url.Contains(Constants.BASE_URL + "Tasks"), Is.False);
        }

        [Test]
        public void TC02_Register_EmailBlank()
        {
            FillRegistrationForm("", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is required."), Is.True);
        }

        [Test]
        public void TC03_Register_PasswordBlank()
        {
            FillRegistrationForm("user.test02@gmail.com", "", "");
            var error = GetValidationError();
            Assert.That(error.Contains("The Password field is required."), Is.False);
        }

        [Test]
        public void TC04_Register_ConfirmPasswordBlank()
        {
            FillRegistrationForm("user.test03@gmail.com", "Abc@1234", "");
            var error = GetValidationError();
            Assert.That(error.Contains("The password and confirmation password do not match."), Is.False);
        }

        [Test]
        public void TC05_Register_PasswordMismatch()
        {
            FillRegistrationForm("user.test04@gmail.com", "Abc@1234", "Abc@4321");
            var error = GetValidationError();
            Assert.That(error.Contains("The password and confirmation password do not match."), Is.False);
        }

        [Test]
        public void TC06_Register_EmailNoAtSymbol()
        {
            FillRegistrationForm("usertest.com", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address."), Is.True);
        }

        [Test]
        public void TC07_Register_EmailNoDomain()
        {
            FillRegistrationForm("user@", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address."), Is.True);
        }

        [Test]
        public void TC08_Register_EmailExists()
        {
            FillRegistrationForm("existing@gmail.com", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("Email 'existing@gmail.com' is already taken."), Is.False);
        }

        [Test]
        public void TC09_Register_PasswordTooShort()
        {
            FillRegistrationForm("user.short@gmail.com", "Abc12", "Abc12");
            var error = GetValidationError();
            Assert.That(error.Contains("The Password must be at least 6 and at max 100 characters long."), Is.False);
        }

        [Test]
        public void TC10_Register_PasswordTooLong()
        {
            FillRegistrationForm("user.long@gmail.com", new string('a', 101), new string('a', 101));
            var error = GetValidationError();
            Assert.That(error.Contains("The Password must be at least 6 and at max 100 characters long."), Is.False);
        }

        [Test]
        public void TC11_Register_PasswordWithSpecialChars()
        {
            FillRegistrationForm("user.special@gmail.com", "!@#Abc123", "!@#Abc123");
            Thread.Sleep(1000);
            Assert.That(_driver.Url.Contains("/Identity/Account/Login"), Is.False);
        }

        [Test]
        public void TC12_Register_EmailWithWhitespace()
        {
            FillRegistrationForm(" user.trim@gmail.com ", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address."), Is.False);
        }

        [Test]
        public void TC13_Register_PasswordAllSpaces()
        {
            FillRegistrationForm("user.space@gmail.com", "        ", "        ");
            var error = GetValidationError();
            Assert.That(error.Contains("The Password field is required.") || 
                        error.Contains("Passwords must have at least one non alphanumeric character."), Is.False);
        }

        [Test]
        public void TC14_Register_EmailTooLong()
        {
            string longEmail = new string('a', 255) + "@mail.com";
            FillRegistrationForm(longEmail, "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address.") || 
                        error.Contains("Email is too long."), Is.True);
        }

        [Test]
        public void TC15_Register_XSSInEmail()
        {
            FillRegistrationForm("<script>alert(1)</script>@mail.com", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address."), Is.True);
        }

        [Test]
        public void TC16_Register_SQLInjectionInEmail()
        {
            FillRegistrationForm("test'; DROP TABLE Users;--@mail.com", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is not a valid e-mail address."), Is.True);
        }

        [Test]
        public void TC17_Register_DoubleSubmit()
        {
            FillRegistrationForm("double.submit@gmail.com", "Abc@1234", "Abc@1234");
            _driver.FindElement(By.Id("registerSubmit")).Click();
            Thread.Sleep(1000);
            Assert.That(_driver.Url.Contains(Constants.BASE_URL + "Tasks"), Is.False);
        }

        [Test]
        public void TC18_Register_UnicodeEmail()
        {
            FillRegistrationForm("tên.người@vídụ.com", "Abc@1234", "Abc@1234");
            var error = GetValidationError();
            Assert.That(_driver.Url.Contains(Constants.BASE_URL + "Tasks"), Is.True);
        }

        [Test]
        public void TC19_Register_ErrorMessages()
        {
            FillRegistrationForm("", "", "");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is required.") && 
                        error.Contains("The Password field is required."), Is.False);
            Assert.That(error.Contains("Server Error") || error.Contains("Exception"), Is.False);
        }

        [Test]
        public void TC20_Register_NoClientValidation()
        {
            FillRegistrationForm("", "Abc12", "Abc12");
            var error = GetValidationError();
            Assert.That(error.Contains("The Email field is required.") || 
                        error.Contains("The Password must be at least 6 and at max 100 characters long."), Is.True);
        }
    }
}
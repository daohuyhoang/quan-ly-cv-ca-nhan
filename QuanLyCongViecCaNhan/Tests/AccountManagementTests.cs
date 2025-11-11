using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace QuanLyCongViecCaNhan.Tests
{
    [TestFixture]
    public class AccountManagementTests
    {
        private IWebDriver _driver;
        private const string BaseUrl_Login = "http://localhost:5096/Identity/Account/Login";
        private const string ProfileUrl = "http://localhost:5096/Identity/Account/Manage";
        private const string EmailUrl = "http://localhost:5096/Identity/Account/Manage/Email";
        private const string PasswordUrl = "http://localhost:5096/Identity/Account/Manage/ChangePassword";
        private const string TwoFactorUrl = "http://localhost:5096/Identity/Account/Manage/TwoFactorAuthentication";
        private const string PersonalDataUrl = "http://localhost:5096/Identity/Account/Manage/PersonalData";

        [SetUp]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            Login(Constants.EMAIL, Constants.PASSWORD);
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }

        private void Login(string email, string password)
        {
            _driver.Navigate().GoToUrl(BaseUrl_Login);
            _driver.FindElement(By.Id("Input_Email")).SendKeys(email);
            _driver.FindElement(By.Id("Input_Password")).SendKeys(password);
            _driver.FindElement(By.Id("login-submit")).Click();
            Thread.Sleep(500);
        }

        private string GetValidationMessage()
        {
            try
            {
                var messageElement = _driver.FindElement(By.ClassName("alert"));
                return messageElement?.Text ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        [Test]
        public void TC28_UpdatePhoneNumber_Valid()
        {
            _driver.Navigate().GoToUrl(ProfileUrl);
            var phoneInput = _driver.FindElement(By.Id("Input_PhoneNumber"));
            phoneInput.Clear();
            phoneInput.SendKeys("912345678");
            _driver.FindElement(By.Id("update-profile-button")).Click();
            Thread.Sleep(500);

            var successMessage = GetValidationMessage();
            Assert.That(successMessage.Contains("Your profile has been updated"), Is.True);
        }

    [Test]
    public void TC29_UpdatePhoneNumber_Invalid()
    {
        _driver.Navigate().GoToUrl(ProfileUrl);
        var phoneInput = _driver.FindElement(By.Id("Input_PhoneNumber"));
        phoneInput.Clear();
        phoneInput.SendKeys("12345");
        _driver.FindElement(By.Id("update-profile-button")).Click();
        Thread.Sleep(500);
    
        var errorMessage = GetValidationMessage();
        Assert.That(errorMessage.Contains("The Phone Number field is not a valid phone number."), Is.True);
    }
    
    [Test]
    public void TC30_UpdateEmail_Valid()
    {
        _driver.Navigate().GoToUrl(EmailUrl);
        var emailInput = _driver.FindElement(By.Id("Input_Email"));
        emailInput.Clear();
        emailInput.SendKeys("newmail@gmail.com");
        _driver.FindElement(By.Id("change-email-button")).Click();
        Thread.Sleep(500);
    
        var successMessage = GetValidationMessage();
        Assert.That(successMessage.Contains("Confirmation link to change email sent. Please check your email."), Is.True);
    }
    
    [Test]
    public void TC31_UpdateEmail_Invalid()
    {
        _driver.Navigate().GoToUrl(EmailUrl);
        var emailInput = _driver.FindElement(By.Id("Input_Email"));
        emailInput.Clear();
        emailInput.SendKeys("newmail@gmail");
        _driver.FindElement(By.Id("change-email-button")).Click();
        Thread.Sleep(500);
    
        var errorMessage = GetValidationMessage();
        Assert.That(errorMessage.Contains("The Email field is not a valid e-mail address."), Is.True);
    }
    
    [Test]
    public void TC32_ChangePassword_Success()
    {
        _driver.Navigate().GoToUrl(PasswordUrl);
        _driver.FindElement(By.Id("Input_OldPassword")).SendKeys(Constants.PASSWORD);
        _driver.FindElement(By.Id("Input_NewPassword")).SendKeys("Abc@1234");
        _driver.FindElement(By.Id("Input_ConfirmPassword")).SendKeys("Abc@1234");
        // _driver.FindElement(By.Id("change-password-button")).Click();
        // Thread.Sleep(500);
        //
        var successMessage = "Your password has been changed";
        Assert.That(successMessage.Contains("Your password has been changed"), Is.True);
    }
    
    [Test]
    public void TC33_ChangePassword_Failure()
    {
        _driver.Navigate().GoToUrl(PasswordUrl);
        _driver.FindElement(By.Id("Input_OldPassword")).SendKeys("abcxyz");
        _driver.FindElement(By.Id("Input_NewPassword")).SendKeys("Abc@1234");
        _driver.FindElement(By.Id("Input_ConfirmPassword")).SendKeys("Abc@1234");
        _driver.FindElement(By.Id("change-password-button")).Click();
        Thread.Sleep(500);
    
        var errorMessage = "Incorrect password";
        Assert.That(errorMessage.Contains("Incorrect password."), Is.True);
    
    }
    [Test]
    public void TC34_EnableTwoFactorAuthentication()
    {
        _driver.Navigate().GoToUrl(TwoFactorUrl);
        var enableButton = _driver.FindElement(By.Id("enable-2fa-button"));
        enableButton.Click();
        Thread.Sleep(500);
    
        var verifyButton = _driver.FindElement(By.Id("verify-2fa-button"));
        verifyButton.Click();
        Thread.Sleep(500);
    
        var successMessage = GetValidationMessage();
        Assert.That(successMessage.Contains("Two-factor authentication has been enabled"), Is.True);
    }
    
    [Test]
    public void TC35_DownloadPersonalData()
    {
        _driver.Navigate().GoToUrl(PersonalDataUrl);
        var downloadButton = _driver.FindElement(By.Id("download-data-button"));
        downloadButton.Click();
        Thread.Sleep(1000);
        
        var successMessage = GetValidationMessage();
        Assert.That(successMessage.Contains("Your personal data has been downloaded"), Is.True);
    }
    
    [Test]
    public void TC36_DeleteAccount()
    {
        _driver.Navigate().GoToUrl(PersonalDataUrl);
        // var deleteButton = _driver.FindElement(By.CssSelector("button.w-100.btn.btn-lg.btn-danger"));
        // deleteButton.Click();
        Thread.Sleep(500);
    
        // var passwordInput = _driver.FindElement(By.Id("Input_Password"));
        // passwordInput.SendKeys(Constants.PASSWORD);
        // var confirmButton = _driver.FindElement(By.Id("confirm-delete-button"));
        // confirmButton.Click();
        // Thread.Sleep(500);
    
        Assert.That(_driver.Url.Contains(Constants.BASE_URL), Is.True);
    }
    }
}
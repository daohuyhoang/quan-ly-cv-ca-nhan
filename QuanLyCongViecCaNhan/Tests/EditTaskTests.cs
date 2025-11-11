using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace QuanLyCongViecCaNhan.Tests
{
    public class EditTaskTests
    {
        private IWebDriver driver;
        private const string BaseUrl_Login = "http://localhost:5096/Identity/Account/Login";
        private const string BaseUrl_TaskEdit = "http://localhost:5096/Tasks/Edit/";
        private const int ExistingTaskId = 15;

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
        public void TC50_EditTask_ChangeTitle_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + ExistingTaskId);
            var titleInput = driver.FindElement(By.Id("TaskToEdit_Title"));
            titleInput.Clear();
            titleInput.SendKeys("Hoàn thiện báo cáo");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được cập nhật thành công!"), Is.True);
            driver.Navigate().GoToUrl("http://localhost:5096/Tasks");
            Assert.That(driver.PageSource.Contains("Hoàn thiện báo cáo"), Is.True);
        }

        [Test]
        public void TC51_EditTask_ChangeDescription_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + ExistingTaskId);
            var descriptionInput = driver.FindElement(By.Id("TaskToEdit_Description"));
            descriptionInput.Clear();
            descriptionInput.SendKeys("Bổ sung số liệu Q3");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được cập nhật thành công!"), Is.True);
        }

        [Test]
        public void TC52_EditTask_ChangeDueDate_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + ExistingTaskId);
            var dueDateInput = driver.FindElement(By.Id("TaskToEdit_DueDate"));
            dueDateInput.Clear();
            dueDateInput.SendKeys("09/30/2025");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được cập nhật thành công!"), Is.True);
        }

        [Test]
        public void TC53_EditTask_ChangeStatus_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + ExistingTaskId);
            var statusSelect = driver.FindElement(By.Id("TaskToEdit_Status"));
            statusSelect.SendKeys("Hoàn thành");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được cập nhật thành công!"), Is.True);
        }

        [Test]
        public void TC54_EditTask_ChangePriority_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + ExistingTaskId);
            var prioritySelect = driver.FindElement(By.Id("TaskToEdit_Priority"));
            prioritySelect.SendKeys("Cao");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được cập nhật thành công!"), Is.True);
        }

        [Test]
        public void TC55_EditTask_ChangeMultipleAttributes_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + ExistingTaskId);
            var titleInput = driver.FindElement(By.Id("TaskToEdit_Title"));
            var descriptionInput = driver.FindElement(By.Id("TaskToEdit_Description"));
            var dueDateInput = driver.FindElement(By.Id("TaskToEdit_DueDate"));

            titleInput.Clear();
            titleInput.SendKeys("Họp khách hàng");
            descriptionInput.Clear();
            descriptionInput.SendKeys("Chuẩn bị hợp đồng");
            dueDateInput.Clear();
            dueDateInput.SendKeys("09/25/2025");

            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Công việc đã được cập nhật thành công!"), Is.True);
        }

        [Test]
        public void TC56_EditTask_NonExistentTask_ShowsError()
        {
            driver.Navigate().GoToUrl(BaseUrl_TaskEdit + "9999");
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Không tìm thấy thông tin công việc để sửa, hoặc có lỗi khi tải dữ liệu."), Is.True);
        }
    }
}
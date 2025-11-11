using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;

namespace QuanLyCongViecCaNhan.Tests
{
    public class FilterTaskTests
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
        public void TC67_FilterTask_ByStatusCompleted_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var statusFilter = new SelectElement(driver.FindElement(By.Id("FilterStatus")));
            statusFilter.SelectByText("Hoàn thành");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var taskRows = driver.FindElements(By.CssSelector("table.table-striped tbody tr"));
            foreach (var row in taskRows)
            {
                var statusCell = row.FindElement(By.CssSelector("td:nth-child(2)"));
                Assert.That(statusCell.Text, Is.EqualTo("Hoàn thành"), "Task list contains non-completed tasks.");
            }
        }

        [Test]
        public void TC68_FilterTask_ByStatusNotCompleted_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var statusFilter = new SelectElement(driver.FindElement(By.Id("FilterStatus")));
            statusFilter.SelectByText("Đang thực hiện");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var taskRows = driver.FindElements(By.CssSelector("table.table-striped tbody tr"));
            foreach (var row in taskRows)
            {
                var statusCell = row.FindElement(By.CssSelector("td:nth-child(2)"));
                Assert.That(statusCell.Text, Is.EqualTo("Đang thực hiện"), "Task list contains completed tasks.");
            }
        }

        [Test]
        public void TC69_FilterTask_ByPriority_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var priorities = new[] { "Cao", "Trung bình", "Thấp" };
            foreach (var priority in priorities)
            {
                var priorityFilter = new SelectElement(driver.FindElement(By.Id("FilterPriority")));
                priorityFilter.SelectByText(priority);
                driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
                Thread.Sleep(500);

                var taskRows = driver.FindElements(By.CssSelector("table.table-striped tbody tr"));
                foreach (var row in taskRows)
                {
                    var priorityCell = row.FindElement(By.CssSelector("td:nth-child(3)"));
                    Assert.That(priorityCell.Text, Is.EqualTo(priority), $"Task list contains tasks with priority other than {priority}.");
                }
            }
        }

        [Test]
        public void TC70_FilterTask_ByDateRange_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var fromDateInput = driver.FindElement(By.Id("FilterFromDate"));
            var toDateInput = driver.FindElement(By.Id("FilterToDate"));
            fromDateInput.SendKeys("09/01/2025");
            toDateInput.SendKeys("09/30/2025");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var taskRows = driver.FindElements(By.CssSelector("table.table-striped tbody tr"));
            foreach (var row in taskRows)
            {
                var dateCell = row.FindElement(By.CssSelector("td:nth-child(4)"));
                var dateText = dateCell.Text;
                if (dateText != "N/A")
                {
                    var date = DateTime.ParseExact(dateText, "dd/MM/yyyy", null);
                    Assert.That(date, Is.InRange(DateTime.Parse("09/01/2025"), DateTime.Parse("09/30/2025")), "Task date is outside the selected range.");
                }
            }
        }

        [Test]
        public void TC71_FilterTask_CombinedConditions_Success()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var statusFilter = new SelectElement(driver.FindElement(By.Id("FilterStatus")));
            statusFilter.SelectByText("Hoàn thành");
            var priorityFilter = new SelectElement(driver.FindElement(By.Id("FilterPriority")));
            priorityFilter.SelectByText("Cao");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var taskRows = driver.FindElements(By.CssSelector("table.table-striped tbody tr"));
            foreach (var row in taskRows)
            {
                var statusCell = row.FindElement(By.CssSelector("td:nth-child(2)"));
                var priorityCell = row.FindElement(By.CssSelector("td:nth-child(3)"));
                Assert.Multiple(() =>
                {
                    Assert.That(statusCell.Text, Is.EqualTo("Hoàn thành"), "Task list contains non-completed tasks.");
                    Assert.That(priorityCell.Text, Is.EqualTo("Cao"), "Task list contains tasks with priority other than Cao.");
                });
            }
        }

        [Test]
        public void TC72_FilterTask_NoResults_DisplaysMessage()
        {
            driver.Navigate().GoToUrl(BaseUrl_Tasks);

            var statusFilter = new SelectElement(driver.FindElement(By.Id("FilterStatus")));
            statusFilter.SelectByText("Hoàn thành");
            var priorityFilter = new SelectElement(driver.FindElement(By.Id("FilterPriority")));
            priorityFilter.SelectByText("Thấp");
            driver.FindElement(By.CssSelector("button.btn.btn-primary")).Click();
            Thread.Sleep(500);

            var pageSource = driver.PageSource;
            Assert.That(pageSource.Contains("Không tìm thấy công việc nào phù hợp với tiêu chí tìm kiếm/lọc của bạn"), Is.True, "No results message not displayed.");
        }
    }
}
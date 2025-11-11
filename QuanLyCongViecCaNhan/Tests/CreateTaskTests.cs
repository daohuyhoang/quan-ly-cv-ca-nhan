using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
namespace QuanLyCongViecCaNhan.Tests;

public class CreateTaskTests
{
    private IWebDriver driver;
    
    private const string BaseUrl_Login = "http://localhost:5096/Identity/Account/Login";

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

    private void Login(string email, string password)
    {
        driver.Navigate().GoToUrl(BaseUrl_Login);
        driver.FindElement(By.Id("Input_Email")).SendKeys(email);
        driver.FindElement(By.Id("Input_Password")).SendKeys(password);
        driver.FindElement(By.Id("login-submit")).Click();
        Thread.Sleep(500);
    }
    
    [Test]
    public void TC37_CreateTask_ValidData_Success()
    {
        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        driver.FindElement(By.Id("TaskInput_Title")).SendKeys("Học kiểm thử");
        driver.FindElement(By.Id("TaskInput_Description")).SendKeys("Hoàn thành testcase");
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("10/05/2025");
        driver.FindElement(By.Id("TaskInput_Priority")).SendKeys("Cao");
        driver.FindElement(By.Id("TaskInput_Status")).SendKeys("Chưa bắt đầu");
        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);
        
        var pageSource = driver.PageSource;
        Assert.That(pageSource.Contains("Công việc đã được tạo thành công!"), Is.True);
    }
    
    [Test]
    public void TC38_CreateTask_EmptyTitle_ShowsError()
    {
        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        driver.FindElement(By.Id("TaskInput_Description")).SendKeys("Test trống tiêu đề");
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("10/05/2025");
        driver.FindElement(By.Id("TaskInput_Priority")).SendKeys("Cao");
        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);

        var errorMessage = driver.PageSource;
        Assert.That(errorMessage.Contains("Tên công việc là bắt buộc."), Is.True);
    }
    
    [Test]
    public void TC39_CreateTask_EmptyDescription_Success()
    {
        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        driver.FindElement(By.Id("TaskInput_Title")).SendKeys("Task không mô tả");
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("10/05/2025");
        driver.FindElement(By.Id("TaskInput_Priority")).SendKeys("Cao");

        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);

        var successMessage = driver.PageSource;
        Assert.That(successMessage.Contains("Công việc đã được tạo thành công!"), Is.True);
    }
    
    [Test]
    public void TC40_CreateTask_PastDueDate_ShowsError()
    {

        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        driver.FindElement(By.Id("TaskInput_Title")).SendKeys("Task quá hạn");
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("01/01/2020");
        driver.FindElement(By.Id("TaskInput_Priority")).SendKeys("Cao");
        
        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);

        var errorMessage = driver.PageSource;
        Assert.That(errorMessage.Contains("Ngày hết hạn không hợp lệ"), Is.True);
    }
    
    [Test]
    public void TC41_CreateTask_NoPriority_DefaultOrError()
    {
        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        driver.FindElement(By.Id("TaskInput_Title")).SendKeys("Task chưa chọn ưu tiên");
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("10/30/2025");

        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);
        var successMessage = driver.PageSource;
        Assert.That(successMessage.Contains("Công việc đã được tạo thành công!"), Is.True); 
    }
    
    [Test]
    public void TC42_CreateTask_OverLengthTitle_ShowsError()
    {

        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        var longTitle = new string('A', 300);
        driver.FindElement(By.Id("TaskInput_Title")).SendKeys(longTitle);
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("10/30/2025");

        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);
        var successMessage = driver.PageSource;
        Assert.That(successMessage.Contains("Tiêu đề quá dài"), Is.True);
    }
    
    [Test]
    public void TC44_CreateTask_SQLInjectionInTitle_Safe()
    {

        driver.Navigate().GoToUrl("http://localhost:5096/Tasks/Create");
        var sqlPayload = "test'); DROP TABLE Tasks;--";
        driver.FindElement(By.Id("TaskInput_Title")).SendKeys(sqlPayload);
        driver.FindElement(By.Id("TaskInput_DueDate")).SendKeys("10/30/2025");
        
        driver.FindElement(By.Id("create")).Click();
        Thread.Sleep(500);
        var successMessage = driver.PageSource;
        Assert.That(successMessage.Contains("Công việc đã được tạo thành công!") || successMessage.Contains(""), Is.True);
        var taskTitle = driver.FindElement(By.Id("TaskInput_Title")).Text;
        Assert.That(taskTitle.Contains(sqlPayload), Is.True);
    }
}
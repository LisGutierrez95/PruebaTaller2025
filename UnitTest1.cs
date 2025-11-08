using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;

namespace PruebaTaller2025
{
    public class Tests
    {

        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            //llammado al dirver que se ve a utilizar
            var options = new EdgeOptions();
            driver = new EdgeDriver(options);
            driver.Manage().Window.Maximize();
        }

        [Test]
        [Category("Bing")]
        [Ignore("Ignorado este test por X")]
        public void Tes1()
        {
            driver.Navigate().GoToUrl("https://www.bing.com/");
        }

        [Test]
        public void LoginExitoso()
        {
            driver.Navigate().GoToUrl("https://practicetestautomation.com/practice-test-login/");
            driver.FindElement(By.Id("username")).SendKeys("student");
            driver.FindElement(By.CssSelector("#password")).SendKeys("Password123");
            driver.FindElements(By.Id("submit")).First().Click();
            Thread.Sleep(5000);

            Assert.That(driver.FindElement(By.XPath("//h1[normalize-space()='Logged In Successfully']")).Displayed, Is.True);
        }
        [Test]
        public void LoginFallidoClave()
        {
            driver.Navigate().GoToUrl("https://practicetestautomation.com/practice-test-login/");
            driver.FindElement(By.Id("username")).SendKeys("student");
            driver.FindElement(By.CssSelector("#password")).SendKeys("Password124");
            driver.FindElements(By.Id("submit")).First().Click();
            Thread.Sleep(5000);

            Assert.That(driver.FindElement(By.XPath("//div[@id='error']")).Displayed, Is.True);
        }
        [Test]
        public void LoginFallidoUsuario()
        {
            driver.Navigate().GoToUrl("https://practicetestautomation.com/practice-test-login/");
            driver.FindElement(By.Id("username")).SendKeys("student5");
            driver.FindElement(By.CssSelector("#password")).SendKeys("Password123");
            driver.FindElements(By.Id("submit")).First().Click();
            Thread.Sleep(5000);

            Assert.That(driver.FindElement(By.XPath("//div[@id='error']")).Displayed, Is.True);
        }


        [TestCase("student", "Password123", true)]
        [TestCase("student", "Password", false)]
        [TestCase("user", "Password123", false)]
        public void logintresEscenarios(String username, String password, bool resutado)
        {
            driver.Navigate().GoToUrl("https://practicetestautomation.com/practice-test-login/");
            driver.FindElement(By.Id("username")).SendKeys(username);
            driver.FindElement(By.CssSelector("#password")).SendKeys(password);
            driver.FindElements(By.Id("submit")).First().Click();
            Thread.Sleep(5000);
            bool loginExitoso = driver.PageSource.Contains("Logged In Successfully");
            Assert.That(loginExitoso, Is.EqualTo(resutado));
        }

        [Test]
        [Retry(2)]
        public void interactuarcheckbox() {
            driver.Navigate().GoToUrl("https://demoqa.com/checkbox");
            // Expandir las opciones
            driver.FindElement(By.XPath("//button[@title='Toggle']")).Click();
            driver.FindElement(By.XPath("//li[3]//span[1]//button[1]")).Click();

            // Seleccionar la opcion Excel
            driver.FindElement(By.CssSelector("label[for='tree-node-excelFile']")).Click();

            Assert.That(driver.FindElement(By.CssSelector(".text-success")).Text, Is.EqualTo("excelFile"));


        }

        [Test]
        public void ddl() {
            driver.Navigate().GoToUrl("https://letcode.in/dropdowns");
            SelectElement fruit = new SelectElement(driver.FindElement(By.CssSelector("#fruits")));
            fruit.SelectByText("Orange");
            Assert.That(fruit.SelectedOption.Text, Is.EqualTo("Orange"));
            Assert.That(driver.FindElement(By.CssSelector("p[class='subtitle']")).Text, Is.EqualTo("You have selected Orange"));
        }


        [TearDown]

        public void finalizar() {

            if (driver != null) {
                driver.Quit();
                driver.Dispose();
               // driver = null;
            }

            
        }

    }
}
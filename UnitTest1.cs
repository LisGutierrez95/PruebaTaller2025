using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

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
        public void TestNavegar()
        {
            driver.Navigate().GoToUrl("https://www.bing.com/");
        }

        [TearDown]

        public void TearDown() {

            driver.Quit();
        }

    }
}
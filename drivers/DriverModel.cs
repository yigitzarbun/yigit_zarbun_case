using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;

namespace yigit_zarbun_case.drivers
{
    public static class DriverFactory
    {
        private static IWebDriver? driver;

        public static IWebDriver GetDriver(string browser = "chrome")
        {
            if (driver == null)
            {
                switch (browser.ToLower())
                {
                    case "firefox":
                        driver = new FirefoxDriver();
                        break;
                    case "edge":
                        driver = new OpenQA.Selenium.Edge.EdgeDriver();
                        break;
                    case "safari":
                        driver = new OpenQA.Selenium.Safari.SafariDriver();
                        break;
                    case "chrome":
                    default:
                        driver = new ChromeDriver();
                        break;
                }

                driver.Manage().Window.Maximize();
                driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            }
            return driver;
        }

        public static void QuitDriver()
        {
            driver?.Quit();
            driver = null;
        }
    }
}

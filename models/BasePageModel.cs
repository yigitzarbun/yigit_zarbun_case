using OpenQA.Selenium;
using System.Threading;
using OpenQA.Selenium.Support.UI;

namespace yigit_zarbun_case.models
{
    public class BasePageModel(IWebDriver driver)
    {
        protected readonly IWebDriver driver = driver;
        private const int defaultTimeoutSeconds = 10;
        public void NavigateToUrl(string url)
        {
            driver.Navigate().GoToUrl(url);
        }

        // Check if element is displayed
        public bool IsElementDisplayed(By by)
        {
            try
            {
                var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(defaultTimeoutSeconds));

                wait.Until(driver => driver.FindElement(by).Displayed);

                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        // Click on element
        public bool ClickElement(By by)
        {
            try
            {
                var wait = new OpenQA.Selenium.Support.UI.WebDriverWait(driver, TimeSpan.FromSeconds(defaultTimeoutSeconds));

                var element = wait.Until(driver => driver.FindElement(by));
                element.Click();

                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        // Wait for X seconds
        public void WaitForXSeconds(int seconds)
        {
            Thread.Sleep(seconds * 1000);
        }

        // Get text of element
        public string GetTextElement(By by)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(defaultTimeoutSeconds));

                var element = wait.Until(driver => driver.FindElement(by));
                return element.Text;
            }
            catch (NoSuchElementException)
            {
                return string.Empty;
            }
        }
    }
}
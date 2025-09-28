using OpenQA.Selenium;
using yigit_zarbun_case.drivers;
using yigit_zarbun_case.models;

namespace yigit_zarbun_case.tests
{
    public class BaseTests
    {
        protected IWebDriver driver = DriverFactory.GetDriver();
        protected BasePageModel basePageModel;
    }
}
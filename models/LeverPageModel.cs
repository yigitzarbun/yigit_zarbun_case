using OpenQA.Selenium;

namespace yigit_zarbun_case.models
{
    public class LeverPageModel : BasePageModel
    {
        public LeverPageModel(IWebDriver driver) : base(driver) { }

        // Job List Header    
        public By JobListHeader => By.XPath(".//div[@class='posting-headline']/h2");
    }
}
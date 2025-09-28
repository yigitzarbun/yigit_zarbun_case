using OpenQA.Selenium;

namespace yigit_zarbun_case.models
{
    public class CareersPageModel : BasePageModel
    {
        public CareersPageModel(IWebDriver driver) : base(driver) { }

        // Teams section
        public By TeamsSection => By.Id("career-find-our-calling");

        // Locations
        public By LocationsSection => By.Id("career-our-location");

        // Life at Insider
        public By LifeAtInsiderSection => By.XPath("//section[contains(@class,'elementor-top-section')]//h2[text()='Life at Insider']");
    }
}
using OpenQA.Selenium;

namespace yigit_zarbun_case.models
{
    public class HomePageModel : BasePageModel

    {
        public HomePageModel(IWebDriver driver) : base(driver) { }

        // Insider Logo
        public By InsiderLogo => By.XPath("//img[@alt='insider_logo']");

        // Navigation
        public By Navigation => By.Id("navigation");

        // Home Logo Reel
        public By HomeLogoReel => By.Id("home_logo_reel");

        // Ins Tabs Slider Section
        public By InsTabsSliderSection => By.ClassName("ins-tabs-slider-section");

        // Ins Bento Section
        public By InsBentoSection => By.ClassName("ins-bento-section");

        // Case Studies Home Header
        public By CaseStudiesHomeHeader => By.Id("case-studies-home-header");

        // Case Studies Home
        public By CaseStudiesHome => By.Id("case-studies-home");

        // Case Studies Home Dots
        public By CaseStudiesHomeDots => By.Id("case-studies-home-dots");

        // On Platform Infinite Cx
        public By OnPlatformInfiniteCx => By.Id("one_platform_infinite_cx");

        // Journey Container
        public By JourneyContainer => By.Id("journey-container");

        // Sirius Ai
        public By SiriusAi => By.Id("sirius_ai");

        // Tabbed Content Home
        public By TabbedContentHome => By.Id("tabbed-content-home");

        // Testimonials
        public By Testimonials => By.Id("testimonials");

        // Home Integrations
        public By HomeIntegrations => By.Id("home-integrations");

        // Home Cta Banner
        public By HomeCtaBanner => By.Id("home-cta-banner");

        // Footer
        public By Footer => By.Id("footer");

        // Company Nav Link
        public By CompanyMenu => By.XPath("//a[@id='navbarDropdownMenuLink' and contains(text(),'Company')]");

        // Company Nav Dropdown Careers List Item
        public By CareersLink => By.XPath("//a[@href='https://useinsider.com/careers/' and text()='Careers']");
    }
}

using OpenQA.Selenium;
using NUnit.Framework;
using yigit_zarbun_case.drivers;
using yigit_zarbun_case.models;

namespace yigit_zarbun_case.tests
{
    public class HomePageTests : BaseTests
    {
    private HomePageModel homePageModel;
        
        public HomePageTests()
        {
        }

        [SetUp]
        public void SetUp()
        {
            // Get driver from DriverFactory
            driver = DriverFactory.GetDriver("chrome");

            // Initialize page model
            homePageModel = new HomePageModel(driver);
        }


        // TEST #1: Visit https://useinsider.com/ and check Insider home page is opened or not
       [Test]
        public void Navigate_To_Insider_Home_Page()
        {
            // Arrange
            homePageModel.NavigateToUrl("https://useinsider.com/");

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.InsiderLogo), "Insider logo is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.Navigation), "Navigation is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.HomeLogoReel), "Home logo reel is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.InsTabsSliderSection), "InsTabs slider section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.InsBentoSection), "InsBento section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.CaseStudiesHomeHeader), "Case Studies header is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.CaseStudiesHome), "Case Studies section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.CaseStudiesHomeDots), "Case Studies dots are not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.OnPlatformInfiniteCx), "On-Platform Infinite CX section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.JourneyContainer), "Journey container is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.SiriusAi), "Sirius AI section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.TabbedContentHome), "Tabbed content section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.Testimonials), "Testimonials section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.HomeIntegrations), "Home integrations section is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.HomeCtaBanner), "Home CTA banner is not displayed on the home page.");
                Assert.That(homePageModel.IsElementDisplayed(homePageModel.Footer), "Footer is not displayed on the home page.");
            });
        }

        [TearDown]
        public void TearDown()
        {
            // Quit driver
            DriverFactory.QuitDriver();
        }
    }
}
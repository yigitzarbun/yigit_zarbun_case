using OpenQA.Selenium;
using NUnit.Framework;
using yigit_zarbun_case.tests;
using yigit_zarbun_case.drivers;
using yigit_zarbun_case.models;

namespace yigit_zarbun_case.tests
{
    public class CareersPageTests : BaseTests
    {
        private CareersPageModel careersPageModel;
        private HomePageModel homePageModel;

        public CareersPageTests()
        {
        }

        [SetUp]
        public void SetUp()
        {
            // Get driver from DriverFactory
            driver = DriverFactory.GetDriver("chrome");

            // Initialize page model
            careersPageModel = new CareersPageModel(driver);
            homePageModel = new HomePageModel(driver);
        }

        // TEST #2: Select the “Company” menu in the navigation bar, select “Careers” and check Career 
        // page, its Locations, Teams, and Life at Insider blocks are open or not        
        [Test]
        public void Check_Careers_Page_Sections_Are_Displayed()
        {
            // Arrange
            careersPageModel.NavigateToUrl("https://useinsider.com/");

            // Act
            homePageModel.ClickElement(homePageModel.CompanyMenu);

            homePageModel.ClickElement(homePageModel.CareersLink);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(careersPageModel.IsElementDisplayed(careersPageModel.TeamsSection), "Teams section is not displayed on the Careers page.");
                Assert.That(careersPageModel.IsElementDisplayed(careersPageModel.LocationsSection), "Locations section is not displayed on the Careers page.");
                Assert.That(careersPageModel.IsElementDisplayed(careersPageModel.LifeAtInsiderSection), "Life at Insider section is not displayed on the Careers page.");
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
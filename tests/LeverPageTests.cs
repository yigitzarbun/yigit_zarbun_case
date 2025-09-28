using OpenQA.Selenium;
using NUnit.Framework;
using yigit_zarbun_case.tests;
using yigit_zarbun_case.drivers;
using yigit_zarbun_case.models;

namespace yigit_zarbun_case.tests
{
    public class LeverPageTests : BaseTests
    {
        private LeverPageModel leverPageModel;
        private CareersQualityAssurancePageModel careersQualityAssurancePageModel;

        public LeverPageTests()
        {
        }

        [SetUp]
        public void SetUp()
        {
            // Get driver from DriverFactory
            driver = DriverFactory.GetDriver("chrome");

            // Initialize page model
            leverPageModel = new LeverPageModel(driver);
            careersQualityAssurancePageModel = new CareersQualityAssurancePageModel(driver);
        }

        // TEST #5: Click the “View Role” button and check that this action redirects us to the Lever Application form page
        [Test]
        public void Check_Navigation_To_Lever_Job_Page()
        {
            // Arrange
            careersQualityAssurancePageModel.NavigateToUrl("https://useinsider.com/careers/quality-assurance/");

            // Act
            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.AcceptCookiesButton);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.AllQaJobsButton);

            careersQualityAssurancePageModel.WaitForXSeconds(10);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.LocationFilter);

            careersQualityAssurancePageModel.WaitForXSeconds(1);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.LocationFilterIstanbulTurkey);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.DepartmentFilter);

            careersQualityAssurancePageModel.WaitForXSeconds(1);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.DepartmentFilterQualityAssurance);

            careersQualityAssurancePageModel.WaitForXSeconds(3);

            // Locate the first job item
            var jobItem = driver.FindElements(careersQualityAssurancePageModel.JobListItems).First();

            var viewRoleBtn = jobItem.FindElement(careersQualityAssurancePageModel.ViewRoleButton);

            // Scroll to View Role button
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", viewRoleBtn);

            careersQualityAssurancePageModel.WaitForXSeconds(2);

            // Get position title on the Careers Quality Assurance page
            string positionTitle = jobItem.FindElement(careersQualityAssurancePageModel.PositionTitle).Text;

            // Click View Role button
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", viewRoleBtn);

            careersQualityAssurancePageModel.WaitForXSeconds(4);

            // Switch to new tab
            driver.SwitchTo().Window(driver.WindowHandles.Last());

            // Assert
            // Assert that the current URL contains "jobs.lever.co/useinsider"
            string currentUrl = driver.Url;
            Assert.That(currentUrl, Does.Contain("jobs.lever.co/useinsider"));

            // Assert that the position title on the Lever job page matches the position title on the Careers Quality Assurance page
            string jobListHeaderText = leverPageModel.GetTextElement(leverPageModel.JobListHeader);
            Assert.That(jobListHeaderText, Is.EqualTo(positionTitle));
        }
        
         [TearDown]
        public void TearDown()
        {
            // Quit driver
            DriverFactory.QuitDriver();
        }
    }
}
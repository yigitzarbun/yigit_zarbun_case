using OpenQA.Selenium;
using NUnit.Framework;
using yigit_zarbun_case.tests;
using yigit_zarbun_case.drivers;
using yigit_zarbun_case.models;

namespace yigit_zarbun_case.tests
{
    public class CareersQualityAssuranceTests : BaseTests
    {
        private CareersQualityAssurancePageModel careersQualityAssurancePageModel;

        public CareersQualityAssuranceTests()
        {
        }

        [SetUp]
        public void SetUp()
        {
            // Get driver from DriverFactory
            driver = DriverFactory.GetDriver("chrome");

            // Initialize page model
            careersQualityAssurancePageModel = new CareersQualityAssurancePageModel(driver);
        }

        // TEST #3:Go to https://useinsider.com/careers/quality-assurance/, click “See all QA jobs”, filter jobs by Location: “Istanbul, Turkey”, 
        // and Department: “Quality Assurance”, check the presence of the jobs list
        [Test]
        public void Check_Quality_Assurance_Jobs_Are_Displayed_For_Istanbul_Turkey_Location()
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

            var jobItems = driver.FindElements(careersQualityAssurancePageModel.JobListItems).ToList();

            // Assert
            Assert.That(jobItems.Count > 0, "No Quality Assurance jobs found for Istanbul, Turkey location.");
        }

        // TEST #4: Check that all jobs’ Position contains “Quality Assurance”, Department contains “Quality Assurance”, and Location contains “Istanbul, Turkey”
        [Test]
        public void Check_All_Quality_Assurance_Job_Descriptions_Have_Quality_Assurance_And_Istanbul_Turkey_Location()
        {
            // Arrange
            careersQualityAssurancePageModel.NavigateToUrl("https://useinsider.com/careers/quality-assurance/");

            // Act
            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.AcceptCookiesButton);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.AllQaJobsButton);

            careersQualityAssurancePageModel.WaitForXSeconds(10);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.LocationFilter);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.LocationFilterIstanbulTurkey);

            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.DepartmentFilter);
            
            careersQualityAssurancePageModel.ClickElement(careersQualityAssurancePageModel.DepartmentFilterQualityAssurance);

            careersQualityAssurancePageModel.WaitForXSeconds(5);

            var jobItems = driver.FindElements(careersQualityAssurancePageModel.JobListItems);

            // Assert
            Assert.That(jobItems.Count, Is.GreaterThan(0), "No job items found after filtering");

            // Scroll to each job item
            foreach (var jobItem in jobItems)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", jobItem);
                Thread.Sleep(200);
            }

            for (int i = 0; i < jobItems.Count; i++)
            {
                careersQualityAssurancePageModel.WaitForXSeconds(2);

                var jobItem = driver.FindElements(careersQualityAssurancePageModel.JobListItems)[i];

                // Get text content
                var positionTitle = jobItem.FindElement(careersQualityAssurancePageModel.PositionTitle).Text;
                var positionDepartment = jobItem.FindElement(careersQualityAssurancePageModel.PositionDepartment).Text;
                var positionLocation = jobItem.FindElement(careersQualityAssurancePageModel.PositionLocation).Text;

                // Assert
                Assert.Multiple(() =>
                {
                    Assert.That(
                        positionTitle.Contains("Quality Assurance"),
                        Is.True,
                        "Position title doesn't contain Quality Assurance"
                    );

                    Assert.That(
                        positionDepartment.Contains("Quality Assurance"),
                        Is.True,
                        "Position department doesn't contain Quality Assurance"
                    );

                    Assert.That(
                        positionLocation.Contains("Istanbul, Turkiye"),
                        Is.True,
                        $"Position location doesn't contain Istanbul, Turkiye"
                    );
                });
            }
        }

        [TearDown]
        public void TearDown()
        {
            // Quit driver
            DriverFactory.QuitDriver();
        }
    }
}
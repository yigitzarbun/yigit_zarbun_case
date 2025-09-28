using OpenQA.Selenium;

namespace yigit_zarbun_case.models
{
    public class CareersQualityAssurancePageModel : BasePageModel
    {
        public CareersQualityAssurancePageModel(IWebDriver driver) : base(driver) { }

        // See All QA Jobs Button
        public By AllQaJobsButton => By.XPath("//a[contains(@href,'qualityassurance')]");

        // Location Filter
        public By LocationFilter => By.CssSelector("span#select2-filter-by-location-container.select2-selection__rendered");

        // Location Filter > Istanbul, Turkey List Item
        public By LocationFilterIstanbulTurkey => By.XPath("//li[contains(@class,'select2-results__option') and text()='Istanbul, Turkiye']");

        // Department Filter
        public By DepartmentFilter => By.CssSelector("span#select2-filter-by-department-container.select2-selection__rendered");

        // Department Filter > Quality Assurance List Item
        public By DepartmentFilterQualityAssurance => By.XPath("//li[contains(@class,'select2-results__option') and text()='Quality Assurance']");

        // Job List Items
        public By JobListItems => By.CssSelector(".position-list-item");

        // Accept Cookies Button
        public By AcceptCookiesButton => By.Id("wt-cli-accept-all-btn");

        // Position Title
        public By PositionTitle => By.XPath(".//p[contains(@class, 'position-title')]");

        // Position Department
        public By PositionDepartment => By.XPath(".//span[contains(@class, 'position-department')]");

        // Position Location
        public By PositionLocation => By.XPath(".//div[contains(@class, 'position-location')]");

        // View Role Button
        public By ViewRoleButton => By.XPath(".//a[text()='View Role']");
    }
}
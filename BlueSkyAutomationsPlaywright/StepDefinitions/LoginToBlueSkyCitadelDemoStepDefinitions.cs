using System;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using static System.Net.Mime.MediaTypeNames;

namespace TestAutomation.StepDefinitions
{
    [Binding]
    public class LoginToBlueSkyCitadelDemoStepDefinitions
    {
        private IBrowser _browser;
        private IPage _page;

        //[BeforeTestRun]
        public static void InstallBrowsers()
        {
            Microsoft.Playwright.Program.Main(new[] { "install", "chromium" });
        }

        [When("I enter a valid {string} and {string}")]
        public async Task WhenIEnterAValidAnd(string username, string password)
        {
            // 🔹 Click the "Login / Register" link to open the form
            await _page.ClickAsync("div.col-lg-2.col-md-4.login-box.my-2.mx-0.align-self-center.text-center > a");

            // Optionally, wait for the login form to appear
            await _page.WaitForSelectorAsync("#username");

            await _page.FillAsync("#username", username);
            await _page.FillAsync("#password", password);

        }


        [Given("I navigate to the login page")]
        public async Task GivenINavigateToTheLoginPage()
        {
            var playwright = await Playwright.CreateAsync();
            _browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
            _page = await _browser.NewPageAsync();

            await _page.GotoAsync("https://crc.blueskycitadel.org/demo/");

        }
        [When("I enter a valid username and password")]
        public async Task WhenIEnterAValidUsernameAndPassword()
        {

            // 🔹 Click the "Login / Register" link to open the form
            await _page.ClickAsync("div.col-lg-2.col-md-4.login-box.my-2.mx-0.align-self-center.text-center > a");

            // Optionally, wait for the login form to appear
            await _page.WaitForSelectorAsync("#username");

            await _page.FillAsync("#username", "testuser@blueskycitadel.org");
            await _page.FillAsync("#password", "My Test123Password!");

        }

        [When("I click the login button")]
        public async Task WhenIClickTheLoginButton()
        {
            await _page.ClickAsync("button[name='login']");
        }

        [Then("I should see the dashboard")]
        public async Task ThenIShouldSeeTheDashboard()
        {
            var header = await _page.InnerTextAsync("h1");
            Assert.That(header, Does.Contain("My Account").IgnoreCase);
        }


        [Then("the name of the User is displayed on the dashboard")]
        public void ThenTheNameOfTheUserIsDisplayedOnTheDashboard()
        {
         
        }

    }
}
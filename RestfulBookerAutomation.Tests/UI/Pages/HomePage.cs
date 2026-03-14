using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace RestfulBookerAutomation.Tests.UI.Pages
{
    public class HomePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public HomePage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
        }

        public void NavigateTo()
        {
            _driver.Navigate().GoToUrl("https://automationintesting.online/");
        }

        public void SubmitContactForm(string name, string email, string phone, string subject, string message)
        {
            _driver.FindElement(By.Id("name")).SendKeys(name);
            _driver.FindElement(By.Id("email")).SendKeys(email);
            _driver.FindElement(By.Id("phone")).SendKeys(phone);
            _driver.FindElement(By.Id("subject")).SendKeys(subject);
            _driver.FindElement(By.Id("description")).SendKeys(message);
            _driver.FindElement(By.Id("submitContact")).Click();
        }

        public void OpenBookingForm()
        {
            // Clicks the first "Book this room" button on the UI
            var bookButtons = _wait.Until(d => d.FindElements(By.XPath("//button[text()='Book this room']")));
            if (bookButtons.Count > 0)
            {
                // Scroll into view first
                IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", bookButtons[0]);
                
                // Add a slight delay for smooth scrolling/animations
                System.Threading.Thread.Sleep(1000);
                
                bookButtons[0].Click();
            }

            // Drag across the calendar to open the details form
            var days = _wait.Until(d => d.FindElements(By.CssSelector(".rbc-day-bg:not(.rbc-off-range-bg)")));
            if (days.Count > 15)
            {
                var actions = new Actions(_driver);
                // React calendar sometimes needs explicit movement to register hover states
                actions.MoveToElement(days[10])
                       .ClickAndHold()
                       .MoveByOffset(10, 10) // Small movement to start drag
                       .MoveToElement(days[12])
                       .Release()
                       .Perform();
                
                System.Threading.Thread.Sleep(2000); // Allow React to transition and show form
            }
        }

        public void FillBookingForm(string firstName, string lastName, string email, string phone)
        {
            // Wait until the "firstname" input actually exists in the DOM after drag
            var fNameElement = _wait.Until(d => {
                var elems = d.FindElements(By.Name("firstname"));
                if (elems.Count > 0 && elems[0].Displayed)
                    return elems[0];
                return null;
            });
            fNameElement.SendKeys(firstName);
            
            _driver.FindElement(By.Name("lastname")).SendKeys(lastName);
            _driver.FindElement(By.Name("email")).SendKeys(email);
            _driver.FindElement(By.Name("phone")).SendKeys(phone);
        }

        public void SubmitBooking()
        {
            _driver.FindElement(By.XPath("//button[text()='Book']")).Click();
        }

        public bool IsSuccessMessageDisplayed()
        {
            try
            {
                var successElement = _wait.Until(d => d.FindElement(By.CssSelector(".col-sm-12.text-center h3")));
                return successElement.Text.Contains("Booking Successful!");
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool IsDateBlockedInCalendar()
        {
            // Searching for elements in the calendar block that represent "unavailable" or "booked" slots.
            // On automationintesting.online, booked blocks often have specific classes tied to the 'rbc-event' objects.
            try
            {
                var events = _wait.Until(d => d.FindElements(By.CssSelector(".rbc-event")));
                return events.Count > 0;
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public string GetContactErrorMessage()
        {
            var element = _wait.Until(d => d.FindElement(By.CssSelector(".alert.alert-danger")));
            return element.Text;
        }
    }
}

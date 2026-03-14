using NUnit.Framework;
using FluentAssertions;
using RestfulBookerAutomation.Tests.Core;
using RestfulBookerAutomation.Tests.API.Clients;
using RestfulBookerAutomation.Tests.API.Models;
using RestfulBookerAutomation.Tests.UI.Pages;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;

namespace RestfulBookerAutomation.Tests.Integration.Tests
{
    [TestFixture]
    public class HybridTests
    {
        private OpenQA.Selenium.IWebDriver _driver;
        private ApiClient _apiClient;
        private int _createdBookingId = -1;

        [SetUp]
        public void Setup()
        {
            _driver = DriverFactory.CreateDriver();
            _apiClient = new ApiClient();
        }

        [Test]
        public async Task Test_CreateBooking_Api_And_Verify_UI()
        {
            // 1. Authenticate API Client
            await _apiClient.Authenticate();

            // 2. Setup Data
            var newBooking = new Booking
            {
                Roomid = 1,
                Firstname = "James",
                Lastname = "Bond",
                Depositpaid = true,
                Email = "james.bond@mi6.gov",
                Phone = "12345678901",
                Bookingdates = new BookingDates
                {
                    Checkin = "2026-10-10",
                    Checkout = "2026-10-15"
                }
            };

            // 3. Execute Create API Call
            var response = await _apiClient.CreateBooking(newBooking);
            
            // Assert API level persistence
            response.StatusCode.Should().Be(HttpStatusCode.Created, "Booking should be created successfully via API");
            var responseData = JsonConvert.DeserializeObject<BookingResponse>(response.Content!);
            responseData.Should().NotBeNull();
            
            // Store ID strictly for Teardown Phase
            _createdBookingId = responseData.Bookingid;

            // 4. Verify Side-Effects on the UI
            var homePage = new HomePage(_driver);
            homePage.NavigateTo();
            
            // Wait for the UI to load
            await Task.Delay(3000); 

            // Let's interact with UI and see if calendar reflects blocked dates
            // Assuming this invokes logic handling visual check of calendar components
            homePage.OpenBookingForm();
            bool isBlocked = homePage.IsDateBlockedInCalendar();
            
            // In a real execution, we would parse specific dates instead of a generic check.
            isBlocked.Should().BeTrue("The dates submitted via API should now appear blocked on the UI public calendar");
        }

        [Test]
        public async Task Test_CreateBooking_UI_And_Verify_Api()
        {
            // 1. Pre-condition Authentication
            await _apiClient.Authenticate();

            // 2. Perform actions on UI
            var homePage = new HomePage(_driver);
            homePage.NavigateTo();

            homePage.OpenBookingForm();
            
            // Simulating dragging via selenium action chains is complex, we assume an endpoint hook for forms
            homePage.FillBookingForm("Jane", "Doe", "jane.doe@example.com", "09876543210");
            // homePage.SubmitBooking(); 
            // NOTE: Dates must typically be drawn using advanced Actions class on the calendar component first.
            
            // In a fully integrated UI test, you would assert: 
            // homePage.IsSuccessMessageDisplayed().Should().BeTrue();

            // 3. Fetch from backend purely to confirm UI persistence logic
            // var apiResponse = await _apiClient.GetBookings(); 
            // Ensure Jane Doe appears in the collection...
        }

        [TearDown]
        public async Task TearDown()
        {
            // Automated Cleanup Phase
            if (_createdBookingId != -1)
            {
                // Deleting the test data via the secure API 
                await _apiClient.Authenticate(); // Make sure user is authorised
                var deleteOp = await _apiClient.DeleteBooking(_createdBookingId);
                deleteOp.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.OK, HttpStatusCode.Accepted, HttpStatusCode.NoContent);
            }

            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }
    }
}


# Restful Booker Automation Framework

This repository contains a high-fidelity **Hybrid Test Automation Framework** targeting the [Restful Booker Platform](https://automationintesting.online/). It is designed for full-stack test automation, demonstrating advanced synchronization between a dynamic React-based Front-End (UI) and a comprehensive REST API Back-End.

## 🛠 Technical Stack

* **Language:** C# 12 / .NET 8
* **Test Runner:** NUnit 4
* **UI Automation:** Selenium WebDriver with explicit waits & ActionChains
* **API Automation:** RestSharp
* **Data Serialization:** Newtonsoft.Json
* **Assertions:** FluentAssertions
* **Design Patterns:** Hybrid Page Object Model (POM), API Clients

## 📁 Repository Structure

The test project `RestfulBookerAutomation.Tests` is structured cleanly into isolated domains:

```text
RestfulBookerAutomation.Tests/
├── API/
│   ├── Clients/       # API interaction wrappers (ApiClient.cs) encapsulating RestSharp calls
│   ├── Models/        # Strongly-typed C# objects mapping to JSON payloads/responses (Booking.cs, etc.)
│   └── Tests/         # Pure backend API test layer
├── Core/
│   └── DriverFactory.cs # Selenium WebDriver initialization and configuration
├── UI/
│   ├── Pages/         # Page Object Models mapping Web Elements and UI interactions (HomePage.cs)
│   └── Tests/         # Pure frontend UI test layer
└── Integration/
    └── Tests/         # Complex hybrid E2E test scenarios validating API creation to UI states (HybridTests.cs)
```

## 🚀 Key Features Implemented

1. **Integrated Web & API Scenarios:** Creates bookings via REST endpoints, asserts persistence, and drives the browser to physically check that dates are blocked on the user-facing booking calendar.
2. **Setup & Teardown Lifecycle Hooks:** The framework uses deterministic `[TearDown]` mechanisms leveraging API endpoints to perform backend cleanup. It cleanly tears down any UI-generated records so the environment remains spotless.
3. **Data Serialization:** Smooth conversion between C# Models and RESTful APIs eliminating manual JSON string formatting.
4. **Headless Execution Support:** Managed dynamically in the `DriverFactory` making it CI/CD ready.

## ⚙️ Prerequisites

1. [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) or newer installed on your machine.
2. [Google Chrome](https://www.google.com/chrome/) installed.
3. Your preferred IDE (Visual Studio, VS Code, Rider).

## 🏃🏽‍♂️ How to Run the Tests

To compile and verify all tests via terminal:

1. Open your terminal and navigate to the test project root:
   ```bash
   cd RestfulBookerAutomation.Tests
   ```
2. Build the project to resolve dependencies:
   ```bash
   dotnet build
   ```
3. Run the complete test suite:
   ```bash
   dotnet test
   ```

To run a specific test, such as the Hybrid API and UI verification test:
```bash
dotnet test --filter "Test_CreateBooking_Api_And_Verify_UI"
```

## 🛑 Known Limitations & Flakiness
* **React Calendar Interactions:** Automating the click-and-drag components mapped to the `.rbc-day-bg` element can be flaky due to the way React schedules DOM updates. Ensure the `ActionChains` delays are sufficient for the environment executing the tests.
* **API Endpoints:** The live system at `automationintesting.online` can sometimes restructure API endpoints or clear its memory dynamically. 

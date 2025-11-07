# ECommerceHubTests

A structured and maintainable automated test suite for the **ECommerceHub** web application. This project uses **.NET 8**, **NUnit**, and **Selenium WebDriver** to validate end‑to‑end functionality, ensure application reliability, and support continuous integration.

---

## ✅ Features

* Automated UI tests built with **Selenium WebDriver**
* Page Object Model (POM) for clean and maintainable test code
* NUnit test framework with clear test grouping
* Support for ChromeDriver and explicit/implicit waits
* Simple project structure designed for scaling test coverage

---

## 📁 Project Structure

```
ECommerceHubTests/
├── Pages/            # Page Object Model classes
├── Tests/            # NUnit test classes
├── Drivers/          # WebDriver handling
├── Utils/            # Helper utilities (selectors, waits, etc.)
└── README.md         # Documentation
```

---

## 🚀 Getting Started

### Prerequisites

* .NET 8 SDK
* Chrome browser
* ChromeDriver (installed automatically from NuGet)

### Install Dependencies

```
dotnet restore
```

### Run Tests

```
dotnet test
```

---

## 🔧 Technologies Used

* **C# / .NET 8**
* **NUnit** for testing
* **Selenium WebDriver** for UI automation
* **ChromeDriver**

---

## 🧪 Writing Tests

Tests follow the Page Object Model pattern. Example:

```csharp
[Test]
public void UserCanLogin()
{
    var loginPage = new LoginPage(driver);
    loginPage.EnterUsername("standard_user");
    loginPage.EnterPassword("secret_sauce");
    loginPage.ClickLogin();

    Assert.That(driver.Url, Does.Contain("/dashboard"));
}
```

---

## 📌 Goals of This Project

* Build real‑world QA automation experience
* Demonstrate testing best practices for a full stack engineering role
* Provide a foundation for CI/CD integration

---

## 🤝 Contributing

Pull requests are welcome. Please follow code style and naming conventions.

---

## 📄 License

This project is open source under the MIT License.

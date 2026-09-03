# TurnUp Portal – Selenium Automation

A C# Selenium WebDriver automation project created to validate key workflows in the TurnUp Portal application through browser-based automation.

## 🧪 Project Overview

This project automates an end-to-end **Time & Material** workflow in the TurnUp Portal, covering login and CRUD operations with validation at each stage.

The automation includes:

* User login validation
* Navigation to the Time & Material module
* Creating a new Time & Material record
* Verifying record creation
* Editing an existing record
* Verifying the updated record
* Deleting the edited record
* Verifying successful deletion

## 🛠️ Technologies & Tools

| Category             | Technology         |
| -------------------- | ------------------ |
| Programming Language | C#                 |
| Automation Tool      | Selenium WebDriver |
| Browser              | Google Chrome      |
| IDE                  | Visual Studio      |
| Version Control      | Git & GitHub       |

## 🔍 Testing & Automation Practices

* Functional Testing
* End-to-End Testing
* UI Testing
* Regression Testing
* Positive Testing
* CRUD Workflow Testing
* Login Validation
* Element Identification using XPath, ID and Name
* Explicit Waits using `WebDriverWait`
* Browser Alert Handling
* Pagination Handling
* Exception Handling
* Automated Result Verification

## 🔄 Automated Workflow

### 1. Login

* Launches Google Chrome
* Navigates to the TurnUp Portal
* Enters valid login credentials
* Verifies successful login

### 2. Create

* Navigates to **Administration → Time & Materials**
* Creates a new Time & Material record
* Enters code, description and price
* Saves the record
* Searches the application to verify that the record was created successfully

### 3. Edit

* Locates the created record
* Updates the code, description and price
* Saves the changes
* Verifies that the updated record is displayed successfully

### 4. Delete

* Locates the edited record
* Initiates deletion
* Handles the confirmation alert
* Verifies that the record has been removed successfully

## ⏱️ Synchronisation & Validation

The automation uses Selenium's `WebDriverWait` to synchronise test execution with dynamic page and grid loading.

The project also includes validation logic to:

* Confirm successful login
* Verify record creation
* Verify record updates
* Verify record deletion
* Search for records across paginated results
* Handle unexpected errors during execution

## 📁 Project Structure

```text
Project-TurnUpPortal/
│
├── TurnUpPortalPageObjectModel/
│   └── Page Object related files
│
├── TurnUpPortalTests/
│   └── Automation test files
│
├── Program.cs
├── .gitignore
└── README.md
```

## 🚀 Getting Started

### Prerequisites

* Visual Studio
* .NET SDK
* Google Chrome
* Selenium WebDriver
* Git

### Running the Automation

1. Clone the repository.
2. Open the project in Visual Studio.
3. Restore the required dependencies.
4. Ensure Google Chrome is installed.
5. Configure the required test credentials.
6. Build the project.
7. Run the automation.

> **Note:** Test credentials should be stored securely and should not be committed to a public repository.

## 🎯 Project Purpose

This project demonstrates practical experience with browser automation using **C# and Selenium WebDriver**, with a focus on validating real-world application workflows through automated UI testing.

It represents one of my foundational Selenium automation projects and forms part of my QA Automation portfolio.



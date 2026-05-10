## How to Run

### Prerequisites
- .NET SDK 8.0 or later
- Allure CLI (optional, for report generation)

### Restore dependencies
```bash
dotnet restore
```

### Build the project
```bash
dotnet build
```

### Run all tests
```bash
dotnet test
```

### Run tests with detailed output
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Generate and open Allure report
Run the tests first:

```bash
dotnet test
```

Then open the Allure report:

```bash
allure serve bin/Debug/net8.0/allure-results
```

### Install Allure CLI
On macOS:
```bash
brew install allure
```

JSONPlaceholder API Test Automation Framework
This project is a .NET 8 API test automation framework for testing the JSONPlaceholder public REST API. It uses NUnit, HttpClient, POCO models, reusable API clients, request/response logging, and Allure reporting.

## Tested Endpoints
- `GET /posts`
- `GET /posts/{id}`
- `POST /posts`
- `PUT /posts/{id}`
- `DELETE /posts/{id}`


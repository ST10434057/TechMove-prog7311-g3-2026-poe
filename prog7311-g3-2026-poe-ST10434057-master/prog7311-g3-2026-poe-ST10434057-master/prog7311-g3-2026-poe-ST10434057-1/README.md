# TechMove Contract and Service Request Management System

## Student Details
Name: Matteo Damilano  
Student Number: ST10434057  
Module: PROG7311

---

## Project Overview
TechMove is an ASP.NET Core MVC web application developed to manage:

- Clients  
- Contracts  
- Service Requests  
- PDF Agreement Uploads  
- Currency Conversion (USD to ZAR)  
- Workflow Validation  
- Unit Testing  

---

## Technologies Used
- ASP.NET Core MVC  
- C#  
- Entity Framework Core  
- SQL Server LocalDB  
- xUnit  
- FluentAssertions  
- GitHub  

---

## Core Features

### Contract Management
- Create and manage contracts  
- Track contract statuses:
  - Draft  
  - Active  
  - Expired  
  - On Hold  

Business Rule:  
A contract must be signed before activation.

---

### Service Requests
- Create service requests linked to contracts  
- Store request costs in USD and ZAR  
- Automatic currency conversion using API  

Business Rule:  
Only active signed contracts can create service requests.

---

### File Uploads
Supports:
- PDF agreement uploads  
- File validation  
- Secure storage  
- File downloads

---

## Database
Main entities:
- Client  
- Contract  
- ServiceRequest  

Relationships:
- One Client → Many Contracts  
- One Contract → Many Service Requests  

Database created using Entity Framework Core migrations.

Run:

```powershell
Update-Database
```

---

## Unit Testing
A separate xUnit test project (`TechMove.Tests`) was created.

Tests cover:
- Currency conversion  
- File validation  
- Workflow rules  

**Total Tests Passed: 11**

Run tests in:
Visual Studio → Test Explorer → Run All

---

## Running the Project
1. Clone the repository

```bash
git clone <repository-url>
```

2. Open solution in Visual Studio

3. Run database migration:

```powershell
Update-Database
```

4. Press F5 to run.

---

## Included in Repository
- Source code  
- EF Core migrations  
- Unit tests  
- Sample SQL seed scripts  
- README  
- .gitignore  

---

## References

Connolly, T. and Begg, C., 2015. *Database Systems: A Practical Approach to Design, Implementation and Management.* 6th ed. Harlow: Pearson.

Gamma, E., Helm, R., Johnson, R. and Vlissides, J., 1994. *Design Patterns: Elements of Reusable Object-Oriented Software.* Boston: Addison-Wesley.

Microsoft, 2024a. ASP.NET Core MVC overview. [online] Available at: <https://learn.microsoft.com/en-us/aspnet/core/mvc/overview> [Accessed 23 April 2026].

Microsoft, 2024b. Entity Framework Core documentation. [online] Available at: <https://learn.microsoft.com/en-us/ef/core/> [Accessed 23 April 2026].

Microsoft, 2024c. Unit testing C# with xUnit. [online] Available at: <https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit> [Accessed 23 April 2026].

Frankfurter, 2024. Frankfurter Foreign Exchange API. [online] Available at: <https://www.frankfurter.app> [Accessed 23 April 2026].
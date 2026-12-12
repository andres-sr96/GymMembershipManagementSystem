# Gym Membership Management System

A multi-project gym management application developed using **C#, ASP.NET Core MVC, Entity Framework Core, SQL Server, Web API, MSTest, and SSRS**.

The system manages gym members, membership plans, trainers, fitness classes, and bookings. It was developed in five modules, each introducing a different part of the application.

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Module 1 - ASP.NET Core MVC and Database](#2-module-1---aspnet-core-mvc-and-database)
3. [Module 2 - ASP.NET Core Web API](#3-module-2---aspnet-core-web-api)
4. [Module 3 - C# Console Application](#4-module-3---c-console-application)
5. [Module 4 - Automated Testing](#5-module-4---automated-testing)
6. [Module 5 - SQL Server Reporting Services](#6-module-5---sql-server-reporting-services)
7. [Technologies Used](#7-technologies-used)
8. [Project Structure](#8-project-structure)
9. [Installation and Setup](#9-installation-and-setup)
10. [Database Information](#10-database-information)

---

# 1. Project Overview

The Gym Membership Management System is designed to simplify the management of gym operations.

The application provides functionality to:

- Register and manage gym members.
- Manage membership plans and prices.
- Manage trainers.
- Manage fitness classes.
- Create and manage class bookings.
- Retrieve and modify member information through a REST API.
- Test application functionality using automated tests.
- Generate reports about memberships and bookings.

The solution contains four main software projects and a collection of SSRS reports.

---

# 2. Module 1 - ASP.NET Core MVC and Database

## Objective

The first module establishes the main web application and its database.

The application follows the Model-View-Controller (MVC) architecture.

### Models

Five main models represent the gym's database entities.

| Model | Description |
|---|---|
| Member | Stores member information, including name, age, email, and membership. |
| Membership | Stores membership tiers and prices. |
| Trainer | Stores trainer information. |
| FitnessClass | Stores available fitness classes. |
| Booking | Stores class bookings made by members. |

### Entity Framework Core

Entity Framework Core is used to communicate with SQL Server.

The `GymContext` class inherits from `DbContext` and provides access to the database tables.

Example:

```csharp
public class GymContext : DbContext
{
    public GymContext(DbContextOptions<GymContext> options)
        : base(options)
    {
    }

    public DbSet<Member> Members { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<FitnessClass> FitnessClasses { get; set; }
    public DbSet<Booking> Bookings { get; set; }
}
```

### Data Validation

Data annotations are used to validate information entered by users.

Example:

```csharp
[Required]
public string FirstName { get; set; }

[Range(18, 100)]
public int Age { get; set; }

[Required]
[EmailAddress]
public string Email { get; set; }
```

These attributes ensure that required fields are provided, ages are within the allowed range, and email addresses follow a valid format.

### CRUD Operations

MVC controllers implement the four main database operations:

- **Create:** Add new records.
- **Read:** Display records and details.
- **Update:** Modify existing records.
- **Delete:** Remove records.

Example of retrieving members with their membership information:

```csharp
var members = await _context.Members
    .Include(m => m.Membership)
    .ToListAsync();

return View(members);
```

The `Include()` method loads related membership information together with each member.

### Membership Plans

Three membership tiers are included:

| Membership | Price |
|---|---:|
| Bronze | $25 |
| Silver | $40 |
| Gold | $60 |

---

# 3. Module 2 - ASP.NET Core Web API

## Objective

The second module introduces a separate project called `GymManagementAPI`.

The API allows external applications to communicate with the gym database through HTTP requests.

### API Endpoints

The MembersController provides the following endpoints:

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Members` | Retrieves all members. |
| GET | `/api/Members/{id}` | Retrieves a member by ID. |
| POST | `/api/Members` | Creates a new member. |
| PUT | `/api/Members/{id}` | Updates an existing member. |
| DELETE | `/api/Members/{id}` | Deletes a member. |

### Example: GET Members

```csharp
[HttpGet]
public async Task<IActionResult> GetMembers()
{
    var members = await _context.Members
        .AsNoTracking()
        .Include(m => m.Membership)
        .ToListAsync();

    return Ok(members);
}
```

The endpoint retrieves member records and returns them as JSON.

### Example: POST Member

```csharp
[HttpPost]
public async Task<IActionResult> CreateMember(Member member)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    _context.Members.Add(member);
    await _context.SaveChangesAsync();

    return CreatedAtAction(
        nameof(GetMember),
        new { id = member.MemberId },
        member);
}
```

The API validates the submitted information, saves the record, and returns a successful creation response.

### Database Connection

The MVC application and API use the same database structure.

This allows both applications to access and manage the same gym information.

---

# 4. Module 3 - C# Console Application

## Objective

The third module introduces a separate console application called `GymManagementClient`.

The console application demonstrates how another C# application can communicate with the Web API.

### Technologies

- C#
- HttpClient
- JSON
- ASP.NET Core Web API

### How It Works

The console application sends HTTP requests to the API instead of accessing the database directly.

Example:

```csharp
using HttpClient client = new HttpClient();

var response = await client.GetAsync(
    "https://localhost:7201/api/Members");

if (response.IsSuccessStatusCode)
{
    var json = await response.Content.ReadAsStringAsync();

    Console.WriteLine(json);
}
```

The `HttpClient` class sends the request, receives the API response, and reads the returned JSON data.

### Application Responsibilities

- MVC application: Provides the web interface.
- Web API: Handles HTTP requests and database operations.
- Console application: Communicates with the API as an external client.

This separation demonstrates how different applications can interact through a REST API.

---

# 5. Module 4 - Automated Testing

## Objective

The fourth module introduces automated testing using MSTest.

The tests verify application behavior, input validation, and CRUD operations.

### Technologies

- MSTest
- Microsoft.NET.Test.Sdk
- C#
- Entity Framework Core

### Tests Implemented

The test project includes tests for:

1. Valid member information.
2. Invalid email addresses.
3. Invalid ages.
4. Missing member records.
5. Create, read, update, and delete operations.
6. Console client API interaction.

### Example: Age Validation Test

```csharp
[TestMethod]
[DataRow(17)]
[DataRow(101)]
[DataRow(0)]
public void InvalidAge_ShouldFailValidation(int age)
{
    var member = new Member
    {
        FirstName = "Test",
        LastName = "User",
        Age = age,
        Email = "test@example.com",
        MembershipId = 1
    };

    var results = new List<ValidationResult>();
    var context = new ValidationContext(member);

    bool isValid = Validator.TryValidateObject(
        member,
        context,
        results,
        true);

    Assert.IsFalse(isValid);
}
```

This test verifies that ages outside the permitted range fail validation.

### Running the Tests

Execute the following command from the solution directory:

```bash
dotnet test GymManagement.Tests
```

MSTest executes the test cases and reports whether they pass or fail.

---

# 6. Module 5 - SQL Server Reporting Services

## Objective

The fifth module introduces reporting using SQL Server Reporting Services (SSRS).

The reports provide summaries of gym members, memberships, and bookings.

### Reports Developed

| Report | Description |
|---|---|
| 01_GymMembersTable | Displays gym member records. |
| 02_GymBookingsMatrix | Summarizes gym bookings using a matrix. |
| 03_GymSalesByTier | Summarizes membership values by tier. |
| 04_MembersByTier | Groups members by membership tier. |
| 05_GymMembershipDrilldown | Provides expandable membership details. |
| GymMembershipSummary | Combines membership information, totals, and a chart. |

### Combined Report Features

The `GymMembershipSummary.rdl` report includes:

- Membership tier parameter.
- All, Bronze, Silver, and Gold filtering.
- Grouped member information.
- Membership value subtotals.
- Grand total.
- Chart showing membership values by tier.
- Report title, date, and page numbers.

### Example SQL Query

The following query joins the Members and Memberships tables:

```sql
SELECT
    Members.MemberId,
    Members.FirstName,
    Members.LastName,
    Members.Email,
    Memberships.Tier,
    Memberships.Price
FROM Members
INNER JOIN Memberships
    ON Members.MembershipId = Memberships.MembershipId;
```

The query retrieves member information together with the corresponding membership tier and price.

**Note:** Membership value represents the price of assigned membership plans, not confirmed payments collected.

---

# 7. Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core MVC | Web application |
| Entity Framework Core | Database access |
| SQL Server | Relational database |
| ASP.NET Core Web API | REST API |
| HttpClient | API communication |
| MSTest | Automated testing |
| SSRS | Reporting |
| Docker | Application containerization |
| Azure SQL | Cloud database |

---

# 8. Project Structure

The solution is organized into separate projects:

```text
GymMembershipManagementSystem/
│
├── GymManagement/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── ViewModels/
│   ├── Views/
│   └── Program.cs
│
├── GymManagementAPI/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   └── Program.cs
│
├── GymManagementClient/
│   ├── Models/
│   └── Program.cs
│
├── GymManagement.Tests/
│   ├── MembersControllerTests.cs
│   └── ValidationTests.cs
│
├── Reports/
│   ├── 01_GymMembersTable.rdl
│   ├── 02_GymBookingsMatrix.rdl
│   ├── 03_GymSalesByTier.rdl
│   ├── 04_MembersByTier.rdl
│   ├── 05_GymMembershipDrilldown.rdl
│   └── GymMembershipSummary.rdl
│
├── Dockerfile.linux
├── .dockerignore
├── .gitignore
├── README.md
└── GymManagement.sln
```

*Note: The Reports folder and solution filename should match the actual repository structure.*

---

# 9. Installation and Setup

## Requirements

Install the following tools:

- Visual Studio
- .NET 10 SDK
- SQL Server LocalDB
- SQL Server Reporting Services tools
- Git

## Step 1: Clone the Repository

```bash
git clone YOUR_REPOSITORY_URL
```

Open the solution in Visual Studio.

## Step 2: Configure the Database

Configure the database connection strings in the MVC and API projects.

Example LocalDB connection string:

```text
Server=(localdb)\MSSQLLocalDB;
Database=GymManagementDB;
Trusted_Connection=True;
MultipleActiveResultSets=true;
TrustServerCertificate=True
```

The MVC project uses `GymDatabase` as its connection string name, while the API uses `DefaultConnection`.

Do not commit production credentials or passwords to the repository.

## Step 3: Apply Database Migrations

Run:

```bash
dotnet ef database update --project GymManagement
```

This creates or updates the database using Entity Framework Core migrations.

## Step 4: Run the MVC Application

```bash
dotnet run --project GymManagement
```

## Step 5: Run the API

```bash
dotnet run --project GymManagementAPI
```

Use the API's configured local address to test its endpoints.

## Step 6: Run the Console Client

```bash
dotnet run --project GymManagementClient
```

Make sure the API is running before starting the console client.

## Step 7: Run Automated Tests

```bash
dotnet test GymManagement.Tests
```

---

# 10. Database Information

The system uses SQL Server and Entity Framework Core.

The main database tables are:

- Members
- Memberships
- Trainers
- FitnessClasses
- Bookings

The MVC application and API share the same database structure.

The project uses SQL Server LocalDB during local development and Azure SQL for cloud deployment.

---

# Conclusion

The Gym Membership Management System demonstrates the development of a multi-project application using ASP.NET Core and SQL Server.

The five modules progressively cover:

1. Web application and database development.
2. REST API development.
3. Communication between applications.
4. Automated software testing.
5. Business reporting using SSRS.

The completed solution provides a centralized way to manage gym information through a web application, API, console client, automated tests, and reporting tools.

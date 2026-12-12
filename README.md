\# Gym Membership Management System



\## Project Overview



The \*\*Gym Membership Management System\*\* is a C# application developed using ASP.NET Core MVC, Entity Framework Core, SQL Server, and ASP.NET Core Web API.



The purpose of this project is to manage gym operations, including members, membership plans, trainers, fitness classes, and bookings.



The solution is divided into five development modules:



1\. ASP.NET Core MVC application and database.

2\. RESTful Web API.

3\. C# console application.

4\. Automated testing with MSTest.

5\. Reporting with SQL Server Reporting Services (SSRS).



\---



\# 1. ASP.NET Core MVC and Database



\## Objective



The first module establishes the main web application and its database. It allows users to manage gym information through a web interface.



\### Technologies

\- ASP.NET Core MVC

\- C#

\- Entity Framework Core

\- SQL Server LocalDB

\- Razor Views

\- Data Annotations



\### Project structure



```text

GymManagement/

│

├── Controllers/

│   ├── MembersController.cs

│   ├── MembershipsController.cs

│   ├── TrainersController.cs

│   ├── FitnessClassesController.cs

│   └── BookingsController.cs

│

├── Data/

│   └── GymContext.cs

│

├── Models/

│   ├── Member.cs

│   ├── Membership.cs

│   ├── Trainer.cs

│   ├── FitnessClass.cs

│   └── Booking.cs

│

├── ViewModels/

├── Views/

├── wwwroot/

├── appsettings.json

└── Program.cs

```



\### Database models



The application uses five main entities:



| Model | Purpose |

|---|---|

| Member | Stores gym member information. |

| Membership | Stores membership tiers and prices. |

| Trainer | Stores trainer information. |

| FitnessClass | Stores available fitness classes. |

| Booking | Connects members with fitness classes. |



\### Entity Framework Core



The `GymContext` class inherits from `DbContext` and provides access to the database tables.



Example:



```csharp

public class GymContext : DbContext

{

&#x20;   public GymContext(DbContextOptions<GymContext> options)

&#x20;       : base(options)

&#x20;   {

&#x20;   }



&#x20;   public DbSet<Member> Members { get; set; }

&#x20;   public DbSet<Membership> Memberships { get; set; }

&#x20;   public DbSet<Trainer> Trainers { get; set; }

&#x20;   public DbSet<FitnessClass> FitnessClasses { get; set; }

&#x20;   public DbSet<Booking> Bookings { get; set; }

}

```



\### Data validation



Data annotations are used to validate user input.



Example:



```csharp

\[Required]

public string FirstName { get; set; }



\[Range(18, 100)]

public int Age { get; set; }



\[Required]

\[EmailAddress]

public string Email { get; set; }

```



\### CRUD operations



The MVC controllers implement CRUD functionality:



\- \*\*Create:\*\* Add new records.

\- \*\*Read:\*\* Display records and their details.

\- \*\*Update:\*\* Modify existing records.

\- \*\*Delete:\*\* Remove records.



For example, the MembersController retrieves members and their membership information:



```csharp

var members = await \_context.Members

&#x20;   .Include(m => m.Membership)

&#x20;   .ToListAsync();



return View(members);

```



The `Include()` method loads the related membership information.



\### Membership tiers



Three membership tiers are included:



| Tier | Price |

|---|---:|

| Bronze | $25 |

| Silver | $40 |

| Gold | $60 |



\---



\# 2. ASP.NET Core Web API



\## Objective



The second module creates a separate Web API project called `GymManagementAPI`.



The API allows other applications to interact with the gym database through HTTP requests.



\### Technologies

\- ASP.NET Core Web API

\- Entity Framework Core

\- SQL Server

\- JSON

\- REST architecture



\### Project structure



```text

GymManagementAPI/

│

├── Controllers/

│   └── MembersController.cs

│

├── Data/

│   └── GymContext.cs

│

├── Models/

├── Properties/

├── appsettings.json

└── Program.cs

```



\### API endpoints



The MembersController provides the following operations:



| HTTP Method | Endpoint | Purpose |

|---|---|---|

| GET | `/api/Members` | Retrieve all members. |

| GET | `/api/Members/{id}` | Retrieve one member. |

| POST | `/api/Members` | Create a member. |

| PUT | `/api/Members/{id}` | Update a member. |

| DELETE | `/api/Members/{id}` | Delete a member. |



\### Example: GET all members



```csharp

\[HttpGet]

public async Task<IActionResult> GetMembers()

{

&#x20;   var members = await \_context.Members

&#x20;       .AsNoTracking()

&#x20;       .Include(m => m.Membership)

&#x20;       .ToListAsync();



&#x20;   return Ok(members);

}

```



The API retrieves member information and returns it as JSON.



\### Example: Create a member



```csharp

\[HttpPost]

public async Task<IActionResult> CreateMember(Member member)

{

&#x20;   if (!ModelState.IsValid)

&#x20;       return BadRequest(ModelState);



&#x20;   \_context.Members.Add(member);

&#x20;   await \_context.SaveChangesAsync();



&#x20;   return CreatedAtAction(

&#x20;       nameof(GetMember),

&#x20;       new { id = member.MemberId },

&#x20;       member);

}

```



The API validates the submitted information, saves the member, and returns a successful creation response.



The API uses the same database as the MVC application, allowing both projects to work with the same gym records.



\---



\# 3. C# Console Application



\## Objective



The third module creates a separate console application called `GymManagementClient`.



This application demonstrates how a C# application can communicate with the Web API without directly accessing the database.



\### Technologies

\- C#

\- .NET

\- HttpClient

\- JSON serialization

\- ASP.NET Core Web API



\### Project structure



```text

GymManagementClient/

│

├── Program.cs

├── Models/

└── Services/

```



\### How it works



The console application sends HTTP requests to the API.



For example, the `HttpClient` class is used to retrieve member information.



```csharp

using HttpClient client = new HttpClient();



var response = await client.GetAsync(

&#x20;   "https://localhost:7201/api/Members");



if (response.IsSuccessStatusCode)

{

&#x20;   var json = await response.Content.ReadAsStringAsync();



&#x20;   Console.WriteLine(json);

}

```



The application can perform member operations through the API.



\### Why this module is important



It demonstrates separation of responsibilities:



\- The MVC application handles the web interface.

\- The API handles HTTP requests and database operations.

\- The console application acts as an API client.



The console application does not need direct database access.



\---



\# 4. Automated Testing with MSTest



\## Objective



The fourth module introduces automated testing to verify that the application behaves correctly and handles invalid input.



\### Technologies

\- MSTest

\- Microsoft.NET.Test.Sdk

\- C#

\- Entity Framework Core



\### Project structure



```text

GymManagement.Tests/

│

├── MembersControllerTests.cs

├── ValidationTests.cs

├── ApiTests.cs

└── GymManagement.Tests.csproj

```



\### Tests implemented



The test project covers:



1\. Valid member input.

2\. Invalid email addresses.

3\. Invalid ages.

4\. Missing member records.

5\. Create, read, update, and delete operations.

6\. Console client API interaction.



\### Example: Age validation test



```csharp

\[TestMethod]

\[DataRow(17)]

\[DataRow(101)]

\[DataRow(0)]

public void InvalidAge\_ShouldFailValidation(int age)

{

&#x20;   var member = new Member

&#x20;   {

&#x20;       FirstName = "Test",

&#x20;       LastName = "User",

&#x20;       Age = age,

&#x20;       Email = "test@example.com",

&#x20;       MembershipId = 1

&#x20;   };



&#x20;   var results = new List<ValidationResult>();

&#x20;   var context = new ValidationContext(member);



&#x20;   bool isValid = Validator.TryValidateObject(

&#x20;       member,

&#x20;       context,

&#x20;       results,

&#x20;       true);



&#x20;   Assert.IsFalse(isValid);

}

```



The test verifies that ages outside the allowed range fail validation.



\### Running the tests



From the solution directory:



```bash

dotnet test GymManagement.Tests

```



The test results indicate whether the tested functionality passes or fails.



\---



\# 5. SQL Server Reporting Services (SSRS)



\## Objective



The fifth module introduces reporting using SQL Server Reporting Services.



The reports provide summaries of gym membership information and bookings.



\### Reports developed



| Report | Description |

|---|---|

| 01\_GymMembersTable | Displays gym member records. |

| 02\_GymBookingsMatrix | Summarizes bookings in a matrix. |

| 03\_GymSalesByTier | Summarizes membership values by tier. |

| 04\_MembersByTier | Groups members by membership tier. |

| 05\_GymMembershipDrilldown | Provides expandable membership details. |

| GymMembershipSummary | Combines membership summaries, totals, and a chart. |



\### Combined report features



The `GymMembershipSummary.rdl` report includes:



\- Membership tier parameter.

\- All, Bronze, Silver, and Gold filtering.

\- Grouped member information.

\- Membership value subtotals.

\- Grand total.

\- Chart showing membership values by tier.

\- Report title, date, and page numbers.



\### Example SQL query



The following query retrieves member information together with membership details:



```sql

SELECT

&#x20;   Members.MemberId,

&#x20;   Members.FirstName,

&#x20;   Members.LastName,

&#x20;   Members.Email,

&#x20;   Memberships.Tier,

&#x20;   Memberships.Price

FROM Members

INNER JOIN Memberships

&#x20;   ON Members.MembershipId = Memberships.MembershipId;

```



The query joins the Members and Memberships tables using `MembershipId`.



\*\*Note:\*\* Membership price totals represent the value of assigned membership plans, not confirmed payments collected.



\---



\# Application Setup



\## Requirements



Install the following tools:



\- Visual Studio

\- .NET 10 SDK

\- SQL Server LocalDB

\- SQL Server Reporting Services tools

\- Git



\## 1. Clone the repository



```bash

git clone https://github.com/andres-sr96/GymMembershipManagementSystem.git

```



Open the solution in Visual Studio.



\## 2. Configure the database



Update the connection string in the appropriate configuration file.



Example LocalDB connection string:



```json

{

&#x20; "ConnectionStrings": {

&#x20;   "GymDatabase": "Server=(localdb)\\\\MSSQLLocalDB;Database=GymManagementDB;Trusted\_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"

&#x20; }

}

```



The API has its own connection string configuration under `DefaultConnection`.



Do not commit passwords, production connection strings, or other secrets to GitHub.



\## 3. Apply database migrations



Run:



```bash

dotnet ef database update --project GymManagement

```



This creates or updates the database using the Entity Framework migrations.



\## 4. Run the MVC application



```bash

dotnet run --project GymManagement

```



\## 5. Run the API



```bash

dotnet run --project GymManagementAPI

```



Use the API's configured local address to test its endpoints.



\## 6. Run the console application



```bash

dotnet run --project GymManagementClient

```



Make sure the API is running before using the console client.



\## 7. Run automated tests



```bash

dotnet test GymManagement.Tests

```



\---



\# Database Information



The system uses SQL Server and Entity Framework Core.



The main tables are:



\- Members

\- Memberships

\- Trainers

\- FitnessClasses

\- Bookings



The MVC application and API share the same database structure.



\---



\# Technologies Summary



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



\---



\# Final Notes



This project demonstrates the development of a multi-project gym management solution.



The five modules progressively introduce:



1\. Web application and database development.

2\. REST API development.

3\. Communication between applications.

4\. Automated software testing.

5\. Business reporting.



The result is a system that manages gym information through a web interface, exposes data through an API, supports external clients, includes automated tests, and provides business reports.


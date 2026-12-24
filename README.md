Library Management System – .NET Web API

1. Project Overview
	The Library Management System is a RESTful Web API developed using ASP.NET Core and Entity Framework Core.
	The application provides functionality to manage libraries, books, and members through CRUD (Create, Read, Update, Delete) operations.
	The solution follows a layered architecture to maintain separation of concerns, improve maintainability, and support future enhancements.

2. Technologies Used
	Technology                          Purpose
	C#                                  Programming language
	.NET 10                             Application framework
	ASP.NET Core Web API                REST API development
	Entity Framework Core 10            ORM and database operations
	SQLite                              Relational database
	Swagger / OpenAPI                   API documentation and testing
	LINQ                                Data querying
	Dependency Injection                Service and repository registration
	Visual Studio                       Development environment

3. Features
a.Library Management
	Create a new library.
	Retrieve all libraries.
	Retrieve a library by ID.
	Update library details.
	Delete a library.
	View total books and members associated with a library.
b.Book Management
	Add books to a library.
	Retrieve all books.
	Retrieve a book by ID.
	Update book information.
	Delete books.
	Track book availability.
c.Member Management
	Register new library members.
	Retrieve all members.
	Retrieve a member by ID.
	Update member information.
	Delete members.
d.Additional Features
	Entity relationships using Entity Framework Core.
	Data validation using Data Annotations.
	Asynchronous database operations.
	Generic repository pattern.
	Service layer for business logic.
	Dependency Injection.
	Centralized exception handling middleware.
	Appropriate HTTP status codes.
	Swagger API documentation.

4. Architecture and Design Principles
a.Controller Layer
	Handles incoming HTTP requests, invokes the appropriate service methods, and returns HTTP responses.
b.Service Layer
	Contains business logic and validation, including:
	Library existence validation.
	Duplicate ISBN validation.
	Duplicate email validation.
	Entity-to-DTO mapping.
	Business rules for deleting libraries.
c.Repository Layer
	Provides a reusable abstraction for database operations through a generic repository interface.
d.Data Layer
	Contains the Entity Framework Core DbContext and entity configurations.
e.DTOs
	Data Transfer Objects are used to control the data exposed through API requests and responses, avoiding direct exposure of database entities.
f.Middleware
	Centralized exception handling provides consistent error responses and logging.

5. Project Architecture

The application follows a layered architecture.

LibraryManagementApplication
 Controllers
	BooksController.cs
	MembersController.cs
	LibrariesController.cs
 Data
	 LibraryDbContext.cs
 Models
	Book.cs
	Member.cs
	Library.cs
 DTOs
	 Book
	 Member
	 Library
 Repositories
	Interfaces
		ILibraryManagementRepository.cs
	Implementations
		LibraryManagementRepository.cs
 Services
	 Interfaces
		IBookService.cs
		IMemberService.cs
		ILibraryService.cs
 Implementations
	BookService.cs
	MemberService.cs
	LibraryService.cs
Middleware
	GlobalExceptionMiddleware.cs
Migrations
Program.cs
appsettings.json
README.md

6. Database Design
The application uses SQLite as its relational database.
Entities
a.Library
	Id (Primary Key)
	Name
	Address
b.Book
	Id (Primary Key)
	Title
	Author
	ISBN
	PublishedYear
	IsAvailable
	LibraryId (Foreign Key)
c.Member
	Id (Primary Key)
	FullName
	Email
	PhoneNumber
	RegistrationDate
	LibraryId (Foreign Key)
d.Entity Relationships
	One Library can have multiple Books.
	One Library can have multiple Members.
	Each Book belongs to one Library.
	Each Member belongs to one Library

7. Prerequisites
	Before running the application, ensure the following are installed:
	Visual Studio 2022 or later with .NET 10 support.
	.NET 10 SDK.
	NuGet package restore support.
	No separate SQL Server installation is required because of SQLite we used.

8. How to Run the Application
Step 1: Clone the Repository
	git clone <YOUR_GITHUB_REPOSITORY_URL>
Step 2: Open the Project
	Open LibraryManagementApplication.sln in Visual Studio.
	Alternatively, navigate to the project directory using a terminal.
Step 3: Restore NuGet Packages
	dotnet restore
Step 4: Configure the Database
	The SQLite connection string is configured in appsettings.json.
	{
	  "ConnectionStrings": {
		"DefaultConnection": "Data Source=LibraryManagement.db"
	  }
	}
Step 5: Apply Database Migrations
	Ensure the EF Core migrations are included in the repository.
	Run:
	dotnet ef database update
	in pacaklage manager console:
	dotnet tool install --global dotnet-ef --version 10.0.16 --if not installed
	dotnet tool update --global dotnet-ef --version 10.0.16  -- if already installed
	The SQLite database will be created automatically when migrations are applied.
Step 6: Run the Application
	dotnet run
	Alternatively, press F5 in Visual Studio.
Step 7: Open Swagger
	Navigate to the Swagger URL displayed in the application terminal, followed by /swagger.
	For example:https://localhost:7040/swagger
	The actual port may differ depending on your launch settings.
	Swagger provides an interface to explore and execute the API endpoints.

9. Validation and Business Rules
	Required fields are validated.
	Maximum string lengths are enforced.
	Email addresses are validated.
	Published year is validated.
	Books and members must reference an existing library.
	A library cannot be deleted while it contains associated books or members.

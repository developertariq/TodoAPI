# TodoAPI
A RESTful To-Do Web API built with ASP.NET Core (.NET 10) and Entity Framework Core. It separates API contracts from database entities using DTOs, validates incoming requests automatically with structured `ProblemDetails` responses, and persists tasks to SQL Server.

### Features & Architecture
- **Clean Layered Structure:** Separates HTTP endpoints (`TodoController`), business/data access (`TodoService`), request/response contracts (`DTOs`), and EF Core entities (`Models`).

- **Request & Response DTOs:** Uses `CreateTodoRequest`, `UpdateTodoRequest`, and `TodoResponse` so clients cannot overwrite internal fields or supply explicit database IDs.

- **Automatic Validation:** Enforces `[Required]` and `[StringLength(200)]` constraints at the model-binding layer, returning consistent RFC 9457 `400 Bad Request` responses.

- **OpenAPI Document:** Exposes the generated OpenAPI specification at `/openapi/v1.json` in development.

- **Comprehensive Test Suite:** Includes controller unit tests (Moq), DTO validation tests, service tests (SQLite in-memory), and end-to-end HTTP integration tests (`WebApplicationFactory`).

### Project Structure

TodoAPI/
├── source/
│   ├── Controllers/
│   │   └── TodoController.cs
│   ├── Data/
│   │   └── TodoContext.cs
│   ├── DTOs/
│   │   └── TodoRequests.cs
│   ├── Migrations/
│   ├── Models/
│   │   └── TodoItem.cs
│   ├── Services/
│   │   ├── ITodoService.cs
│   │   └── TodoService.cs
│   ├── Program.cs
│   └── TodoAPI.http
└── test/
    └── TodoAPI.Tests/
        ├── TodoApiTests.cs
        ├── TodoControllerTests.cs
        ├── TodoRequestTests.cs
        └── TodoServiceTests.cs

### Getting Started

#### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server Express / LocalDB

#### 1. Configure the Connection String

By default, source/appsettings.json connects to a local SQL Server instance using Windows Authentication. Update ConnectionStrings:DefaultConnection if needed, or store credentials safely using User Secrets:

```
##### bash

dotnet user-secrets init --project source
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True;" --project source
```

#### 2. Create the Database

Apply the EF Core migrations to create the database and TodoItems table:
```
dotnet ef database update --project source
```

#### 3. Build and Run the API

Start the application from the repository root:
```
dotnet run --project source
```

Once running, the OpenAPI JSON specification is available at:
```
http://localhost:<port>/openapi/v1.json
```
Press Ctrl + C in the terminal to stop the server.

### API Endpoints
Using TodoAPI (`api/todo`) as an example, a standard To-Do API performs four main operations:

| Method | Endpoint | Description |	Success | Error |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/todo` | Retrieve all to-do items (ordered by ID) | `200 OK` | - | 
| `GET` | `/api/todo/{id}` | Retrieve a single to-do item by ID | `200 OK` | `404 Not Found` | 
| `POST` | `/api/todo` | Create a new to-do item | `201 Created` | `400 Bad Request` |
| `PUT` | `/api/todo/{id}` | Update an existing to-do item | `204 No Content` | `400 Bad Request`,`404 Not Found` |
| `DELETE` | `/api/todo/{id}` | Delete a to-do item by ID | `204 No Content` | `404 Not Found` |


### Testing with .http Files

You can test the endpoints directly in Visual Studio or VS Code (with the **REST Client** extension) using `source/TodoAPI.http`:


#### Get All Items

```
**http**

GET {{TodoAPI_HostAddress}}/api/todo/
Accept: application/json

###
```

#### Get Item by ID
```
http

GET {{TodoAPI_HostAddress}}/api/todo/1
Accept: application/json

###
```

#### Create a New Item
```
**http**

POST {{TodoAPI_HostAddress}}/api/todo/
Content-Type: application/json

{
  "title": "Build a Todo API",
  "isComplete": false
}   

###
```

#### Update an Existing Item

**Note:** The item ID is passed in the route URL only—no id field is required in the JSON body.

```
**http**

PUT {{TodoAPI_HostAddress}}/api/todo/{id}
Content-Type: application/json

{
  "title": "Build a Todo API",
  "isComplete": true
} 

###
```

#### Delete an Item
```
**http**

DELETE {{TodoAPI_HostAddress}}/api/todo/1

###
```

### Running Tests

Run the full test suite (unit, validation, SQLite service, and HTTP integration tests) from the repository root:
```
**bash**
dotnet test
```


### Key Improvements Made to Your README

- **Fixed outdated `PUT` example:** Removed `"id": {id}` from the `PUT` request JSON body so it matches your updated `UpdateTodoRequest` DTO (`title` and `isComplete` only).
- **Added `--project source` to commands:** Ensures `dotnet run` and `dotnet ef` work directly from your repository root where the `source/` and `test/` folders live.
- **Documented your real architecture:** Highlighted DTOs, RFC 9457 validation, `/openapi/v1.json`, and your multi-layer xUnit test suite.

# TodoAPI

A RESTful To-Do Web API built with **ASP.NET Core (.NET 10)** and **Entity Framework Core**. It separates API contracts from database entities using DTOs, validates incoming requests automatically with structured `ProblemDetails` responses, and persists tasks to SQL Server.

## Features & Architecture

- **Clean Layered Structure:** Separates HTTP endpoints (`TodoController`), business/data access (`TodoService`), request/response contracts (`DTOs`), and EF Core entities (`Models`).

- **Request & Response DTOs:** Uses `CreateTodoRequest`, `UpdateTodoRequest`, and `TodoResponse` so clients cannot overwrite internal fields or supply explicit database IDs.

- **Automatic Validation:** Enforces `[Required]` and `[StringLength(200)]` constraints at the model-binding layer, returning consistent RFC 9457 `400 Bad Request` responses.

- **OpenAPI Document:** Exposes the generated OpenAPI specification at `/openapi/v1.json` in development.

- **Comprehensive Test Suite:** Includes controller unit tests (Moq), DTO validation tests, service tests (SQLite in-memory), and end-to-end HTTP integration tests (`WebApplicationFactory`).

## Project Structure
![](./docs/architecture.svg)
## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server Express / LocalDB
- EF Core CLI tool:

```bash
dotnet tool install --global dotnet-ef
```

### 1. Check the Connection String

`source/appsettings.json` uses `Server=localhost\SQLEXPRESS` with Windows authentication, so no password is stored in the repository. If your SQL Server instance has a different name, change `ConnectionStrings:DefaultConnection`.

If you use SQL authentication (User Id and Password), keep the password out of Git with User Secrets:

```bash
dotnet user-secrets init --project source
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=<SERVER-NAME>;Database=TodoDb;User Id=sa;Password=<your-password>;TrustServerCertificate=True;" --project source
```

### 2. Create the Database

Apply the EF Core migrations to create the database and `TodoItems` table:

```bash
dotnet ef database update --project source
```

### 3. Build and Run the API

Start the application from the repository root:

```bash
dotnet run --project source
```

The API runs on `http://localhost:5180` (configured in `source/Properties/launchSettings.json`). Once running, the OpenAPI JSON specification is available at:

```text
http://localhost:5180/openapi/v1.json
```

Press `Ctrl + C` in the terminal to stop the server.

## API Endpoints

The API exposes these endpoints under `/api/todo`:

| Method   | Endpoint         | Description                              | Success          | Error                             |
| :------- | :--------------- | :--------------------------------------- | :--------------- | :-------------------------------- |
| `GET`    | `/api/todo`      | Retrieve all to-do items (ordered by ID) | `200 OK`         | -                                 |
| `GET`    | `/api/todo/{id}` | Retrieve a single to-do item by ID       | `200 OK`         | `404 Not Found`                   |
| `POST`   | `/api/todo`      | Create a new to-do item                  | `201 Created`    | `400 Bad Request`                 |
| `PUT`    | `/api/todo/{id}` | Update an existing to-do item            | `204 No Content` | `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/todo/{id}` | Delete a to-do item by ID                | `204 No Content` | `404 Not Found`                   |

## Example

Commands use bash syntax (Git Bash on Windows, macOS, Linux).

### Create a To-Do Item (`POST /api/todo`)

**Request:**

```bash
curl -i -X POST http://localhost:5180/api/todo \
  -H "Content-Type: application/json" \
  -d '{"title":"Build a Todo API","isComplete":false}'
```

**Response (`201 Created`):**

```http
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8
Location: http://localhost:5180/api/todo/1

{"id":1,"title":"Build a Todo API","isComplete":false}
```

### Validation Error (`POST /api/todo` with blank title)

**Request:**

```bash
curl -i -X POST http://localhost:5180/api/todo \
  -H "Content-Type: application/json" \
  -d '{"title":"   ","isComplete":false}'
```

**Response (`400 Bad Request`):**

```http
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": [
      "The Title field is required."
    ]
  }
}
```

### Get All Items (`GET /api/todo`)

**Request:**

```bash
curl -i http://localhost:5180/api/todo
```

**Response (`200 OK`):**

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

[{"id":1,"title":"Build a Todo API","isComplete":false}]
```

### Get a single item (`GET /api/todo/{id}`)

**Request:**

```bash
curl -i http://localhost:5180/api/todo/1
```

**Response (`200 OK`):**

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{"id":1,"title":"Build a Todo API","isComplete":false}
```

### Update an Item (`PUT /api/todo/{id}`)

**Note:** The item ID is passed in the route URL only—no `id` field is required in the JSON body.

**Request:**

```bash
curl -i -X PUT http://localhost:5180/api/todo/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Build a Todo API","isComplete":true}'
```

**Response (`204 No Content`):**

```http
HTTP/1.1 204 No Content
```

### Delete an Item (`DELETE /api/todo/{id}`)

**Request:**

```bash
curl -i -X DELETE http://localhost:5180/api/todo/1
```

**Response (`204 No Content`):**

```http
HTTP/1.1 204 No Content
```

_(Requesting or deleting a non-existent ID returns `404 Not Found`.)_

## Testing with `.http` File

`source/TodoAPI.http` contains a ready-to-run request for every endpoint. Open it in Visual Studio, or in VS Code with the REST Client extension, and click **Send Request**.

## Running Tests

The tests don't need SQL Server. They use SQLite in memory.

Run the full test suite (unit, validation, SQLite service, and HTTP integration tests) from the repository root:

```bash
dotnet test
```

## Acknowledgements

- Started from Microsoft Learn's "Create a web API with ASP.NET Core" tutorial, then extended with DTOs, EF Core and SQL Server, validation and tests.
- Code review, test suggestions and README feedback from Claude (Anthropic).
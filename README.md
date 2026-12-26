# TodoAPI
A RESTful To-Do Web API built with ASP.NET Core (.NET 10) and Entity Framework Core. It separates API contracts from database entities using DTOs, validates incoming requests automatically with structured `ProblemDetails` responses, and persists tasks to SQL Server.

### Features & Architecture
- **Clean Layered Structure:** Separates HTTP endpoints (`TodoController`), business/data access (`TodoService`), request/response contracts (`DTOs`), and EF Core entities (`Models`).

- **Request & Response DTOs:** Uses `CreateTodoRequest`, `UpdateTodoRequest`, and `TodoResponse` so clients cannot overwrite internal fields or supply explicit database IDs.

- **Automatic Validation:** Enforces `[Required]` and `[StringLength(200)]` constraints at the model-binding layer, returning consistent RFC 9457 `400 Bad Request` responses.

- **OpenAPI Document:** Exposes the generated OpenAPI specification at `/openapi/v1.json` in development.

- **Comprehensive Test Suite:** Includes controller unit tests (Moq), DTO validation tests, service tests (SQLite in-memory), and end-to-end HTTP integration tests (`WebApplicationFactory`).

### Project Structure
!(<svg class="light" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 303.6 512" width="303.6" height="512" id="m65badb__root" data-diagram-type="ascii"><style>.mercat text{font-family:'Google Sans',Roboto,Arial,sans-serif;fill:var(--m-text);dominant-baseline:central}.mercat .m-edge .m-path{fill:none;stroke:var(--m-line);stroke-width:1.5px}.mercat .m-note .m-label{fill:var(--m-note-text)}.mercat .t-label{font-size:13px;font-weight:500}#m65badb__root{--m-text:#1f1f1f;--m-line:#80868b;--m-note-text:#1f1f1f}#m65badb__root.dark{--m-text:#e3e3e3;--m-line:#ababab;--m-note-text:#e3e3e3}#m65badb__root .bus-line{fill:none;stroke:var(--m-line);stroke-width:1.5px;stroke-linecap:round;stroke-linejoin:round}#m65badb__root .annotation-text{fill:var(--m-text);font-size:13px;font-weight:500;white-space:pre}#m65badb__root text{font-family:Google Sans Mono, Roboto Mono, monospace}</style><g class="mercat mercat-ascii"><g class="m-edge" id="m65badb__edge__pt__a1__0" data-role="connector"><line x1="19.25" y1="47" x2="36.25" y2="47" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a2__0" data-role="connector"><line x1="53.25" y1="69" x2="70.25" y2="69" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a3__0" data-role="connector"><line x1="87.25" y1="91" x2="104.25" y2="91" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a4__0" data-role="connector"><line x1="53.25" y1="113" x2="70.25" y2="113" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a5__0" data-role="connector"><line x1="87.25" y1="135" x2="104.25" y2="135" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a6__0" data-role="connector"><line x1="53.25" y1="157" x2="70.25" y2="157" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a7__0" data-role="connector"><line x1="87.25" y1="179" x2="104.25" y2="179" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a8__0" data-role="connector"><line x1="53.25" y1="201" x2="70.25" y2="201" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a9__0" data-role="connector"><line x1="53.25" y1="223" x2="70.25" y2="223" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a10__0" data-role="connector"><line x1="87.25" y1="245" x2="104.25" y2="245" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a11__0" data-role="connector"><line x1="53.25" y1="267" x2="70.25" y2="267" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a12__0" data-role="connector"><line x1="87.25" y1="289" x2="104.25" y2="289" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a13__0" data-role="connector"><line x1="87.25" y1="311" x2="104.25" y2="311" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a14__0" data-role="connector"><line x1="53.25" y1="333" x2="70.25" y2="333" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a15__0" data-role="connector"><line x1="53.25" y1="355" x2="70.25" y2="355" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a16__0" data-role="connector"><line x1="19.25" y1="377" x2="36.25" y2="377" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a17__0" data-role="connector"><line x1="53.25" y1="399" x2="70.25" y2="399" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a18__0" data-role="connector"><line x1="87.25" y1="421" x2="104.25" y2="421" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a19__0" data-role="connector"><line x1="87.25" y1="443" x2="104.25" y2="443" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a20__0" data-role="connector"><line x1="87.25" y1="465" x2="104.25" y2="465" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__a21__0" data-role="connector"><line x1="87.25" y1="487" x2="104.25" y2="487" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__pt__0" data-role="connector"><line x1="19.25" y1="47" x2="19.25" y2="377" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__pt__1" data-role="connector"><line x1="53.25" y1="69" x2="53.25" y2="355" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__pt__2" data-role="connector"><line x1="87.25" y1="289" x2="87.25" y2="311" class="m-path bus-line"/></g><g class="m-edge" id="m65badb__edge__pt__pt__3" data-role="connector"><line x1="87.25" y1="421" x2="87.25" y2="487" class="m-path bus-line"/></g><g class="m-node m-note" id="m65badb__note__a0" data-role="annotation"><text x="15" y="25" class="m-label t-label annotation-text" text-anchor="start">TodoAPI/</text></g><g class="m-node m-note" id="m65badb__note__a1" data-role="annotation"><text x="49" y="47" class="m-label t-label annotation-text" text-anchor="start">source/</text></g><g class="m-node m-note" id="m65badb__note__a2" data-role="annotation"><text x="83" y="69" class="m-label t-label annotation-text" text-anchor="start">Controllers/</text></g><g class="m-node m-note" id="m65badb__note__a3" data-role="annotation"><text x="117" y="91" class="m-label t-label annotation-text" text-anchor="start">TodoController.cs</text></g><g class="m-node m-note" id="m65badb__note__a4" data-role="annotation"><text x="83" y="113" class="m-label t-label annotation-text" text-anchor="start">Data/</text></g><g class="m-node m-note" id="m65badb__note__a5" data-role="annotation"><text x="117" y="135" class="m-label t-label annotation-text" text-anchor="start">TodoContext.cs</text></g><g class="m-node m-note" id="m65badb__note__a6" data-role="annotation"><text x="83" y="157" class="m-label t-label annotation-text" text-anchor="start">DTOs/</text></g><g class="m-node m-note" id="m65badb__note__a7" data-role="annotation"><text x="117" y="179" class="m-label t-label annotation-text" text-anchor="start">TodoRequests.cs</text></g><g class="m-node m-note" id="m65badb__note__a8" data-role="annotation"><text x="83" y="201" class="m-label t-label annotation-text" text-anchor="start">Migrations/</text></g><g class="m-node m-note" id="m65badb__note__a9" data-role="annotation"><text x="83" y="223" class="m-label t-label annotation-text" text-anchor="start">Models/</text></g><g class="m-node m-note" id="m65badb__note__a10" data-role="annotation"><text x="117" y="245" class="m-label t-label annotation-text" text-anchor="start">TodoItem.cs</text></g><g class="m-node m-note" id="m65badb__note__a11" data-role="annotation"><text x="83" y="267" class="m-label t-label annotation-text" text-anchor="start">Services/</text></g><g class="m-node m-note" id="m65badb__note__a12" data-role="annotation"><text x="117" y="289" class="m-label t-label annotation-text" text-anchor="start">ITodoService.cs</text></g><g class="m-node m-note" id="m65badb__note__a13" data-role="annotation"><text x="117" y="311" class="m-label t-label annotation-text" text-anchor="start">TodoService.cs</text></g><g class="m-node m-note" id="m65badb__note__a14" data-role="annotation"><text x="83" y="333" class="m-label t-label annotation-text" text-anchor="start">Program.cs</text></g><g class="m-node m-note" id="m65badb__note__a15" data-role="annotation"><text x="83" y="355" class="m-label t-label annotation-text" text-anchor="start">TodoAPI.http</text></g><g class="m-node m-note" id="m65badb__note__a16" data-role="annotation"><text x="49" y="377" class="m-label t-label annotation-text" text-anchor="start">test/</text></g><g class="m-node m-note" id="m65badb__note__a17" data-role="annotation"><text x="83" y="399" class="m-label t-label annotation-text" text-anchor="start">TodoAPI.Tests/</text></g><g class="m-node m-note" id="m65badb__note__a18" data-role="annotation"><text x="117" y="421" class="m-label t-label annotation-text" text-anchor="start">TodoApiTests.cs</text></g><g class="m-node m-note" id="m65badb__note__a19" data-role="annotation"><text x="117" y="443" class="m-label t-label annotation-text" text-anchor="start">TodoControllerTests.cs</text></g><g class="m-node m-note" id="m65badb__note__a20" data-role="annotation"><text x="117" y="465" class="m-label t-label annotation-text" text-anchor="start">TodoRequestTests.cs</text></g><g class="m-node m-note" id="m65badb__note__a21" data-role="annotation"><text x="117" y="487" class="m-label t-label annotation-text" text-anchor="start">TodoServiceTests.cs</text></g></g></svg><img width="304" height="512" alt="diagram" src="https://github.com/user-attachments/assets/0cd03aeb-b43c-47b3-b431-67930ec129a3" />
)

### Getting Started

#### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server Express / LocalDB

#### 1. Configure the Connection String

By default, source/appsettings.json connects to a local SQL Server instance using Windows Authentication. Update ConnectionStrings:DefaultConnection if needed, or store credentials safely using User Secrets:

```bash
dotnet user-secrets init --project source
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True;" --project source
```

#### 2. Create the Database

Apply the EF Core migrations to create the database and TodoItems table:
```bash
dotnet ef database update --project source
```

#### 3. Build and Run the API

Start the application from the repository root:
```bash
dotnet run --project source
```

Once running, the OpenAPI JSON specification is available at:
```text
http://localhost:<port>/openapi/v1.json
```
Press `Ctrl + C` in the terminal to stop the server.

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

```http

GET {{TodoAPI_HostAddress}}/api/todo/
Accept: application/json

###
```

#### Get Item by ID
```http

GET {{TodoAPI_HostAddress}}/api/todo/1
Accept: application/json

###
```

#### Create a New Item
```http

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

```http

PUT {{TodoAPI_HostAddress}}/api/todo/{id}
Content-Type: application/json

{
  "title": "Build a Todo API",
  "isComplete": true
} 

###
```

#### Delete an Item
```http

DELETE {{TodoAPI_HostAddress}}/api/todo/1

###
```

### Running Tests

Run the full test suite (unit, validation, SQLite service, and HTTP integration tests) from the repository root:
```bash
dotnet test
```


### Key Improvements Made to Your README

- **Fixed outdated `PUT` example:** Removed `"id": {id}` from the `PUT` request JSON body so it matches your updated `UpdateTodoRequest` DTO (`title` and `isComplete` only).
- **Added `--project source` to commands:** Ensures `dotnet run` and `dotnet ef` work directly from your repository root where the `source/` and `test/` folders live.
- **Documented your real architecture:** Highlighted DTOs, RFC 9457 validation, `/openapi/v1.json`, and your multi-layer xUnit test suite.

# TodoAPI
This to-do API stores tasks in memory or in a database. It validates incoming requests against defined rules and returns clean JSON, so multiple frontends can share the same data.

### Create the database
Requires SQL Server Express, or change the connection string.
```
dotnet ef database update --project source
```
### Core operations (CRUD)
Using TodoAPI (`api/todo`) as an example, a standard To-Do API performs four main operations:

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/todo` | Retrieve all to-do items |
| `GET` | `/api/todo/{id}` | Retrieve a single to-do item by ID |
| `POST` | `/api/todo` | Create a new to-do item |
| `PUT` | `/api/todo/{id}` | Update an existing to-do item |
| `DELETE` | `/api/todo/{id}` | Delete a to-do item by ID |

### Build and run the finished web API
Build and start the web API by running the following command:
```
dotnet run
```
### Test the controller with an Http file
1. Install a REST client extension.
2. Open **TodoAPI.http** file.
3. Add a new **CRUD** to call the `Todo` endpoint under the `###` seperator.
4. Select the **Send Request** command above this new **CRUD** call.


To query for a all `to-do` items,
```
GET {{TodoAPI_HostAddress}}/api/todo/
Accept: application/json

###
```

To query for a single `to-do` item, you can make another **GET** request, but pass in an `id` parameter by using the following command:

```
GET {{TodoAPI_HostAddress}}/api/todo/{id}
Accept: application/json

###
```

Make a **POST** request to add a new `to-do` item,
```
POST {{TodoAPI_HostAddress}}/api/todo/
Content-Type: application/json

{
  "title": "Build a Todo API",
  "isComplete": false
}   

###
```

Update `Build a Todo API` item is completed to `true` with a **PUT** request,

```
PUT {{TodoAPI_HostAddress}}/api/todo/{id}
Content-Type: application/json

{
  "id": {id},
  "title": "Build a Todo API",
  "isComplete": true
} 

###
```

To delete `to-do` item through the **DELETE** action,
```
DELETE {{TodoAPI_HostAddress}}/api/todo/{id}

###
```
Return to the dotnet terminal in the drop-down list in Visual Studio Code and shut down the web API by selecting CTRL+C on your keyboard.


### Run Full Test Suite

From root TodoAPI folder, run:

```
dotnet test
```
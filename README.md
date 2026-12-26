# TodoAPI
This to-do API stores tasks in memory or in a database. It validates incoming requests against defined rules and returns clean JSON, so multiple frontends can share the same data.

### Create the database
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
1. Open **TodoAPI.http**

2. Add a new **GET** to call the `Todo` endpoint under the `###` seperator:
```
GET {{TodoAPI_HostAddress}}/api/todo/
Accept: application/json

###
```
3. Select the **Send Request** command above this new **GET** call.

The preceding command returns a list of all todos in JSON:
```
HTTP/1.1 200 OK
Connection: close
Content-Type: application/json; charset=utf-8
Date: Wed, 23 Dec 2026 06:01:21 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "title": "Buy Groceries",
    "isComplete": false
  },
  {
    "id": 2,
    "title": "Veggie",
    "isComplete": false
  }
]
```
4. To query for a single `to-do` item, you can make another **GET** request, but pass in an `id` parameter by using the following command:

```
GET {{TodoAPI_HostAddress}}/api/todo/2
Accept: application/json

###
```
The preceding command returns `Veggie` with the following output:

```
HTTP/1.1 200 OK
Connection: close
Content-Type: application/json; charset=utf-8
Date: Wed, 23 Dec 2026 06:04:04 GMT
Server: Kestrel
Transfer-Encoding: chunked

{
  "id": 2,
  "title": "Veggie",
  "isComplete": false
}
```
#### Implement CRUD operations

1. Make a **POST** request to add a new `to-do` item in HttpRepl by using the following command:
```
POST {{TodoAPI_HostAddress}}/api/todo/
Content-Type: application/json

{
  "title": "Build a Todo API",
  "isComplete": false
}   

###
```
The preceding command returns the newly created to-do:

```
HTTP/1.1 201 Created
Connection: close
Content-Type: application/json; charset=utf-8
Date: Wed, 23 Dec 2026 06:08:15 GMT
Server: Kestrel
Location: http://localhost:5180/api/Todo/3
Transfer-Encoding: chunked

{
  "id": 3,
  "title": "Build a Todo API",
  "isComplete": false
}
```

2. Update `Buy Groceries` item is completed to `true` with a **PUT** request by using the following command:

```
PUT {{TodoAPI_HostAddress}}/api/todo/1
Content-Type: application/json

{
  "id": 1,
  "title": "Buy Groceries",
  "isComplete": true
} 

###
```
The preceding command returns the following output that indicates success:

```
HTTP/1.1 204 No Content
Connection: close
Date: Wed, 23 Dec 2026 05:45:17 GMT
Server: Kestrel
```

To verify that the `to-do` item was updated, rerun the **GET** action by using the following command:
```
GET {{TodoAPI_HostAddress}}/api/todo/1
Accept: application/json

###
```
The preceding command returns the newly updated task:
```
HTTP/1.1 200 OK
Connection: close
Content-Type: application/json; charset=utf-8
Date: Wed, 23 Dec 2026 05:50:28 GMT
Server: Kestrel
Transfer-Encoding: chunked

{
  "id": 1,
  "title": "Buy Groceries",
  "isComplete": true
}
```

3. Our API can also delete the newly created `to-do` item through the **DELETE** action if you run the following command:
```
DELETE {{TodoAPI_HostAddress}}/api/todo/3

###
```
The preceding command returns a `204 No Content` result for success:

```
HTTP/1.1 204 No Content
Connection: close
Date: Wed, 23 Dec 2026 06:17:52 GMT
Server: Kestrel
```

To verify that the `to-do` item was removed, rerun the **GET** action by using the following command:
```
GET {{TodoAPI_HostAddress}}/api/todo/
Accept: application/json

###
```
The preceding command returns the original `todos` as results:
```
HTTP/1.1 200 OK
Connection: close
Content-Type: application/json; charset=utf-8
Date: Wed, 23 Dec 2026 06:21:21 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "title": "Buy Groceries",
    "isComplete": true
  },
  {
    "id": 2,
    "title": "Veggie",
    "isComplete": false
  }
]
```
### Test the controller with Command-Line HTTP Read-Eval-Print Loop (REPL)
1. Open the existing httprepl terminal, or open a new integrated terminal from Visual Studio Code by selecting Terminal > New Terminal from the main menu.

2. Connect to our web API by running the following command:


```bash
httprepl https://localhost:{PORT}
```

Alternatively, run the following command at any time while HttpRepl is running:

```bash
connect https://localhost:5092 --openapi /openapi/v1.json
```

3. To see the newly available `api` endpoint, run the following command:
```bash
ls
```

```bash
http://localhost:5180/> ls
.     []
api   []
```
4. Go to the `api` endpoint by running the following command:

```bash
cd api
```

The preceding command detects all APIs available on the connected endpoint. It should display the following code:
```bash
http://localhost:5180/api> ls
.      []
..     []
Todo   [GET|POST]
```

5. Go to the `Todo` endpoint by running the following command:
```bash
cd todo
```

The preceding command shows an output of available APIs for the `Todo` endpoint:
```bash
http://localhost:5180/api> cd todo
/api/todo    [GET|POST]
```
6. Make a GET request in HttpRepl by using the following command:

```bash
get
```

The preceding command returns a list of all todos in JSON:

```bash
http://localhost:5180/api/todo> get
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Mon, 21 Dec 2026 06:13:43 GMT
Server: Kestrel
Transfer-Encoding: chunked

[
  {
    "id": 1,
    "title": "Learn C#",
    "isComplete": false
  },
  {
    "id": 2,
    "title": "Build a web API",
    "isComplete": false
  },
  {
    "id": 3,
    "title": "Write unit tests",
    "isComplete": false
  }
]
```

7. To query for a single todo item, you can make another GET request, but pass in an id parameter by using the following command:

```bash
get 1
```
The preceding command returns `Learn C#` with the following output:
```
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Mon, 21 Dec 2026 06:17:38 GMT
Server: Kestrel
Transfer-Encoding: chunked

{
  "id": 1,
  "title": "Learn C#",
  "isComplete": false
}
```
8. Our API also handles situations where the item doesn't exist. Call the API again, but pass in an invalid todo item `id` parameter by using the following command:

```
get 5
```
The preceding command returns a `404 Not Found` error with the following output:

```
HTTP/1.1 404 Not Found
Content-Type: application/problem+json; charset=utf-8
Date: Mon, 21 Dec 2026 06:21:33 GMT
Server: Kestrel
Transfer-Encoding: chunked

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "traceId": "00-c64c11031cca249faa7c24a765f8f6f8-b2ec2590dfe99c37-00"
}
```

9. Return to the dotnet terminal in the drop-down list in Visual Studio Code and shut down the web API by selecting CTRL+C on your keyboard.


### Run Full Test Suite

From root TodoAPI folder, run:

```
dotnet test
```
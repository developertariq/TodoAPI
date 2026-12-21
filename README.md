# TodoAPI
My older programming skills, plus a focused refresh of modern .NET and SQL Server. This is the fastest route to a paid remote job.

## Test the controller with Command Line HTTP Read-Eval-Print Loop (REPL)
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


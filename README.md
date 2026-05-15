# Bookstore ADO.NET Assignment Project

This project implements the full daily assignment requirements using ASP.NET Core Web API and ADO.NET.

## What is implemented

- SQL database connectivity via `SqlConnection`
- CRUD operations for books
- Stored procedures for add/update/delete
- Parameterized SQL queries to prevent SQL injection
- Connected architecture with `SqlDataReader`
- Disconnected architecture with `SqlDataAdapter`, `DataSet`, and `DataTable`
- Basic input validation and error-safe patterns

## Project structure

- `Controllers/BooksController.cs` API endpoints
- `Repositories/BookRepository.cs` database access layer
- `Models/` request and entity models
- `sql/setup.sql` database table + stored procedures

## Setup

1. Run `sql/setup.sql` in SQL Server.
2. Update connection string in `appsettings.json` if needed.
3. Restore/build/run:
   - `dotnet restore`
   - `dotnet build`
   - `dotnet run`

## API endpoints

- `GET /api/books/reader` list books using `SqlDataReader`
- `GET /api/books/dataset` list books using `DataSet`
- `POST /api/books` add a book using stored procedure
- `PUT /api/books/{id}` update a book using stored procedure
- `DELETE /api/books/{id}` delete a book using stored procedure
- `PATCH /api/books/{id}/price?newPrice=499` update price through `DataSet` + `DataAdapter`
- `GET /api/books/sql-injection-demo?title=abc` demonstration endpoint

## Example create payload

```json
{
  "title": "Clean Architecture",
  "author": "Robert C. Martin",
  "price": 599,
  "stock": 12
}
```

using System.Data;
using BookstoreAdoNet.Models;
using BookstoreAdoNet.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAdoNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookRepository repository) : ControllerBase
{
    [HttpGet("reader")]
    public async Task<ActionResult<List<Book>>> GetWithReader(CancellationToken cancellationToken)
    {
        var books = await repository.GetAllWithDataReaderAsync(cancellationToken);
        return Ok(books);
    }

    [HttpGet("dataset")]
    public async Task<ActionResult<object>> GetWithDataSet(CancellationToken cancellationToken)
    {
        var dataSet = await repository.GetAllAsDataSetAsync(cancellationToken);
        var booksTable = dataSet.Tables["Books"];
        if (booksTable is null)
        {
            return Ok(Array.Empty<object>());
        }

        var rows = booksTable.AsEnumerable().Select(ToAnonymousBook).ToList();
        return Ok(rows);
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] BookUpsertRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var id = await repository.AddWithStoredProcedureAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetWithReader), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] BookUpsertRequest request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var updated = await repository.UpdateWithStoredProcedureAsync(id, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteWithStoredProcedureAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPatch("{id:int}/price")]
    public async Task<ActionResult> UpdatePriceWithDataSet(int id, [FromQuery] decimal newPrice, CancellationToken cancellationToken)
    {
        if (newPrice <= 0)
        {
            return BadRequest("Price must be greater than zero.");
        }

        var updated = await repository.UpdatePriceWithDataSetAsync(id, newPrice, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpGet("sql-injection-demo")]
    public ActionResult<object> SqlInjectionDemo([FromQuery] string title = "Clean Code")
    {
        var unsafeQuery = $"SELECT * FROM Books WHERE Title = '{title}'";
        const string safeQuery = "SELECT * FROM Books WHERE Title = @Title";

        return Ok(new
        {
            unsafeQuery,
            safeQuery,
            message = "Always use parameterized queries with SqlParameter."
        });
    }

    private static object ToAnonymousBook(DataRow row)
    {
        return new
        {
            Id = row.Field<int>("Id"),
            Title = row.Field<string>("Title"),
            Author = row.Field<string>("Author"),
            Price = row.Field<decimal>("Price"),
            Stock = row.Field<int>("Stock"),
            CreatedAt = row.Field<DateTime>("CreatedAt")
        };
    }
}

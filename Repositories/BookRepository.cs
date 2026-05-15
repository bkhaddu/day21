using System.Data;
using BookstoreAdoNet.Models;
using Microsoft.Data.SqlClient;

namespace BookstoreAdoNet.Repositories;

public class BookRepository(IConfiguration configuration) : IBookRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("DefaultConnection is not configured.");

    public async Task<List<Book>> GetAllWithDataReaderAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
                           SELECT Id, Title, Author, Price, Stock, CreatedAt
                           FROM dbo.Books
                           ORDER BY Id;
                           """;

        var books = new List<Book>();
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);

        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.CloseConnection, cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                Price = reader.GetDecimal(3),
                Stock = reader.GetInt32(4),
                CreatedAt = reader.GetDateTime(5)
            });
        }

        return books;
    }

    public async Task<DataSet> GetAllAsDataSetAsync(CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT Id, Title, Author, Price, Stock, CreatedAt FROM dbo.Books ORDER BY Id;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        using var adapter = new SqlDataAdapter(sql, connection);
        var dataSet = new DataSet();
        adapter.Fill(dataSet, "Books");

        return dataSet;
    }

    public async Task<int> AddWithStoredProcedureAsync(BookUpsertRequest request, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_AddBook", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@Title", request.Title.Trim());
        command.Parameters.AddWithValue("@Author", request.Author.Trim());
        command.Parameters.AddWithValue("@Price", request.Price);
        command.Parameters.AddWithValue("@Stock", request.Stock);

        var output = new SqlParameter("@NewBookId", SqlDbType.Int) { Direction = ParameterDirection.Output };
        command.Parameters.Add(output);

        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);

        return (int)output.Value;
    }

    public async Task<bool> UpdateWithStoredProcedureAsync(int id, BookUpsertRequest request, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_UpdateBook", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Title", request.Title.Trim());
        command.Parameters.AddWithValue("@Author", request.Author.Trim());
        command.Parameters.AddWithValue("@Price", request.Price);
        command.Parameters.AddWithValue("@Stock", request.Stock);

        await connection.OpenAsync(cancellationToken);
        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    public async Task<bool> DeleteWithStoredProcedureAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("dbo.sp_DeleteBook", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@Id", id);

        await connection.OpenAsync(cancellationToken);
        var rows = await command.ExecuteNonQueryAsync(cancellationToken);
        return rows > 0;
    }

    public async Task<bool> UpdatePriceWithDataSetAsync(int id, decimal newPrice, CancellationToken cancellationToken = default)
    {
        const string sql = "SELECT Id, Title, Author, Price, Stock, CreatedAt FROM dbo.Books WHERE Id = @Id;";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        using var adapter = new SqlDataAdapter(sql, connection);
        adapter.SelectCommand!.Parameters.AddWithValue("@Id", id);

        var commandBuilder = new SqlCommandBuilder(adapter);
        var dataSet = new DataSet();
        adapter.Fill(dataSet, "Books");

        var table = dataSet.Tables["Books"];
        if (table is null || table.Rows.Count == 0)
        {
            return false;
        }

        table.Rows[0]["Price"] = newPrice;
        adapter.UpdateCommand = commandBuilder.GetUpdateCommand();
        var updatedRows = adapter.Update(dataSet, "Books");

        return updatedRows > 0;
    }
}

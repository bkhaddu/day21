using System.Data;
using BookstoreAdoNet.Models;

namespace BookstoreAdoNet.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllWithDataReaderAsync(CancellationToken cancellationToken = default);
    Task<DataSet> GetAllAsDataSetAsync(CancellationToken cancellationToken = default);
    Task<int> AddWithStoredProcedureAsync(BookUpsertRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateWithStoredProcedureAsync(int id, BookUpsertRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteWithStoredProcedureAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> UpdatePriceWithDataSetAsync(int id, decimal newPrice, CancellationToken cancellationToken = default);
}

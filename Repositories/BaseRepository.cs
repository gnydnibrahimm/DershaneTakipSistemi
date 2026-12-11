using DershaneTakipSistemi.Database;
using DershaneTakipSistemi.Interfaces;
using MySqlConnector;

namespace DershaneTakipSistemi.Repositories;

/// <summary>
/// SOYUTLAMA (Abstraction) & KALITIM (Inheritance):
/// IRepository&lt;T&gt; sözleşmesini uygulayan soyut temel repository sınıfı.
/// Tüm somut MySQL repository sınıfları bu sınıftan türeyerek ortak bağlantı yönetimini miras alır.
/// </summary>
public abstract class BaseRepository<T> : IRepository<T> where T : class
{
    protected readonly DatabaseConnectionFactory ConnectionFactory;

    protected BaseRepository(DatabaseConnectionFactory connectionFactory)
    {
        ConnectionFactory = connectionFactory;
    }

    protected Task<MySqlConnection> BaglantiAcAsync()
        => ConnectionFactory.CreateOpenConnectionAsync();

    public abstract Task<List<T>> GetAllAsync();
    public abstract Task<T?> GetByIdAsync(int id);
    public abstract Task<int> AddAsync(T entity);
    public abstract Task<bool> UpdateAsync(T entity);
    public abstract Task<bool> DeleteAsync(int id);
}

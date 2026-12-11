using MySqlConnector;

namespace DershaneTakipSistemi.Database;

/// <summary>
/// FACTORY PATTERN: MySQL veritabanı bağlantılarını tek merkezden yapılandırır ve üretir.
/// </summary>
public class DatabaseConnectionFactory
{
    private readonly string _connectionString;

    public DatabaseConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MySqlConnection")
            ?? throw new InvalidOperationException("MySqlConnection bağlantı dizesi appsettings.json içinde bulunamadı.");
    }

    public async Task<MySqlConnection> CreateOpenConnectionAsync()
    {
        var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }

    public string GetConnectionString() => _connectionString;
}

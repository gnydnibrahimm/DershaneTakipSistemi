namespace DershaneTakipSistemi.Interfaces;

/// <summary>
/// SOYUTLAMA (Abstraction) & GENERIC SÖZLEŞME:
/// Tüm veritabanı repository sınıflarının uygulamak zorunda olduğu temel CRUD operasyonlarını tanımlar.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<int> AddAsync(T entity);
    Task<bool> UpdateAsync(T entity);
    Task<bool> DeleteAsync(int id);
}

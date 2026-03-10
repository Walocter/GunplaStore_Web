using Webthoitrang_2485.Models;

namespace Webthoitrang_2485.Repositories
{
    public interface ICategoryRepository 
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> GetByIdAsync(int id);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(int id);
    }
}

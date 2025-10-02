using UserManagementAPI.Core.Entities;
using UserManagementAPI.Core.Models;

namespace UserManagementAPI.Core.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByEmailAsync(string email);
        Task<PagedResponse<User>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task<bool> DeleteAsync(Guid id, string deletedBy);
        Task<bool> EmailExistsAsync(string email, Guid? excludeUserId = null);
    }
}

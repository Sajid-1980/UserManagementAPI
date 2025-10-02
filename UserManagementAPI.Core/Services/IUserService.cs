using UserManagementAPI.Core.Models;

namespace UserManagementAPI.Core.Services
{
    public interface IUserService
    {
        Task<BaseResponse<UserResponse>> CreateUserAsync(UserCreateRequest request);
        Task<BaseResponse<PagedResponse<UserResponse>>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse<UserResponse>> GetUserByIdAsync(Guid id);
        Task<BaseResponse<UserResponse>> UpdateUserAsync(Guid id, UserUpdateRequest request, string updatedBy);
        Task<BaseResponse<bool>> DeleteUserAsync(Guid id, string deletedBy);
    }
}

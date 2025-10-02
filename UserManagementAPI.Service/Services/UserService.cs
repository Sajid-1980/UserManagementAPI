using System.Security.Cryptography;
using System.Text;
using UserManagementAPI.Core.Entities;
using UserManagementAPI.Core.Models;
using UserManagementAPI.Core.Repositories;
using UserManagementAPI.Core.Services;

namespace UserManagementAPI.Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<BaseResponse<UserResponse>> CreateUserAsync(UserCreateRequest request)
        {
            try
            { 
                var validationResult = ValidateUserCreateRequest(request);
                if (!validationResult.Success)
                {
                    return BaseResponse<UserResponse>.ErrorResponse(validationResult.Message, validationResult.Errors);
                } 

                if (await _userRepository.EmailExistsAsync(request.Email))
                {
                    return BaseResponse<UserResponse>.ErrorResponse("Email already exists");
                }
                 
                CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

                var user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    PhoneNumber = request.PhoneNumber,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    CreatedBy = "System"
                };

                var createdUser = await _userRepository.AddAsync(user);
                var userResponse = MapToUserResponse(createdUser);

                return BaseResponse<UserResponse>.SuccessResponse(userResponse, "User created successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<UserResponse>.ErrorResponse($"Error creating user: {ex.Message}");
            }
        }

        public async Task<BaseResponse<PagedResponse<UserResponse>>> GetAllUsersAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                if (pageNumber < 1 || pageSize < 1 || pageSize > 100)
                {
                    return BaseResponse<PagedResponse<UserResponse>>.ErrorResponse("Invalid pagination parameters");
                }

                var pagedUsers = await _userRepository.GetAllAsync(pageNumber, pageSize);
                var userResponses = pagedUsers.Items.Select(MapToUserResponse).ToList();

                var pagedResponse = new PagedResponse<UserResponse>
                {
                    Items = userResponses,
                    PageNumber = pagedUsers.PageNumber,
                    PageSize = pagedUsers.PageSize,
                    TotalCount = pagedUsers.TotalCount
                };

                return BaseResponse<PagedResponse<UserResponse>>.SuccessResponse(pagedResponse, "Users retrieved successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<PagedResponse<UserResponse>>.ErrorResponse($"Error retrieving users: {ex.Message}");
            }
        }

        public async Task<BaseResponse<UserResponse>> GetUserByIdAsync(Guid id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return BaseResponse<UserResponse>.ErrorResponse("User not found");
                }

                var userResponse = MapToUserResponse(user);
                return BaseResponse<UserResponse>.SuccessResponse(userResponse, "User retrieved successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<UserResponse>.ErrorResponse($"Error retrieving user: {ex.Message}");
            }
        }

        public async Task<BaseResponse<UserResponse>> UpdateUserAsync(Guid id, UserUpdateRequest request, string updatedBy)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    return BaseResponse<UserResponse>.ErrorResponse("User not found");
                }

                // Update user properties
                user.Name = request.Name;
                user.PhoneNumber = request.PhoneNumber;
                user.UpdatedBy = updatedBy;

                var updatedUser = await _userRepository.UpdateAsync(user);
                var userResponse = MapToUserResponse(updatedUser);

                return BaseResponse<UserResponse>.SuccessResponse(userResponse, "User updated successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<UserResponse>.ErrorResponse($"Error updating user: {ex.Message}");
            }
        }

        public async Task<BaseResponse<bool>> DeleteUserAsync(Guid id, string deletedBy)
        {
            try
            {
                var result = await _userRepository.DeleteAsync(id, deletedBy);
                if (!result)
                {
                    return BaseResponse<bool>.ErrorResponse("User not found");
                }

                return BaseResponse<bool>.SuccessResponse(true, "User deleted successfully");
            }
            catch (Exception ex)
            {
                return BaseResponse<bool>.ErrorResponse($"Error deleting user: {ex.Message}");
            }
        }

        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private static UserResponse MapToUserResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                LastLoginDate = user.LastLoginDate,
                DateCreated = user.DateCreated,
                DateUpdated = user.DateUpdated,
                IsActive = user.IsActive
            };
        }

        private static BaseResponse<UserResponse> ValidateUserCreateRequest(UserCreateRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.Name))
                errors.Add("Name is required");

            if (string.IsNullOrWhiteSpace(request.Email))
                errors.Add("Email is required");
            else if (!IsValidEmail(request.Email))
                errors.Add("Email format is invalid");

            if (string.IsNullOrWhiteSpace(request.Password))
                errors.Add("Password is required");
            else if (request.Password.Length < 6)
                errors.Add("Password must be at least 6 characters long");

            if (errors.Any())
            {
                return BaseResponse<UserResponse>.ErrorResponse("Validation failed", errors);
            }

            return BaseResponse<UserResponse>.SuccessResponse(null!);
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Core.Models;
using UserManagementAPI.Core.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<ActionResult<BaseResponse<UserResponse>>> CreateUser(UserCreateRequest request)
        {
            var result = await _userService.CreateUserAsync(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetUser), new { id = result.Data!.Id }, result);
        }

        [HttpGet]
        public async Task<ActionResult<BaseResponse<PagedResponse<UserResponse>>>> GetAllUsers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _userService.GetAllUsersAsync(pageNumber, pageSize);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BaseResponse<UserResponse>>> GetUser(Guid id)
        {
            var result = await _userService.GetUserByIdAsync(id);

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BaseResponse<UserResponse>>> UpdateUser(Guid id, UserUpdateRequest request)
        {
            var result = await _userService.UpdateUserAsync(id, request, "API User");

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<BaseResponse<bool>>> DeleteUser(Guid id)
        {
            var result = await _userService.DeleteUserAsync(id, "API User");

            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Get all active users
        /// </summary>
        /// <returns>List of active users</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving users");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Get users with pagination
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Number of items per page (default: 10, max: 100)</param>
        /// <returns>Paginated list of users</returns>
        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<User>>> GetUsersPaged(int page = 1, int pageSize = 10)
        {
            try
            {
                // Validate pagination parameters
                if (page < 1)
                {
                    _logger.LogWarning("Invalid page number: {Page}", page);
                    return BadRequest("Page number must be greater than 0");
                }

                if (pageSize < 1 || pageSize > 100)
                {
                    _logger.LogWarning("Invalid page size: {PageSize}", pageSize);
                    return BadRequest("Page size must be between 1 and 100");
                }

                var result = await _userService.GetUsersPagedAsync(page, pageSize);
                _logger.LogInformation("Retrieved {Count} users for page {Page}", result.Data.Count(), page);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving paginated users");
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Get a specific user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving user with ID {UserId}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user</returns>
        [HttpPost]
        public async Task<ActionResult<User>> CreateUser(CreateUserDto createUserDto)
        {
            try
            {
                // Validate model state
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user creation: {ModelState}", ModelState);
                    return BadRequest(ModelState);
                }

                // Check if email already exists
                if (await _userService.EmailExistsAsync(createUserDto.Email))
                {
                    _logger.LogWarning("Attempted to create user with existing email: {Email}", createUserDto.Email);
                    return BadRequest("A user with this email already exists");
                }

                var user = await _userService.CreateUserAsync(createUserDto);
                _logger.LogInformation("User created successfully with ID: {UserId}", user.Id);
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating user with email: {Email}", createUserDto.Email);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateUserDto">User update data</param>
        /// <returns>Updated user</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<User>> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                // Validate model state
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user update: {ModelState}", ModelState);
                    return BadRequest(ModelState);
                }

                // Validate ID parameter
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID provided: {UserId}", id);
                    return BadRequest("Invalid user ID");
                }

                // Check if user exists
                if (!await _userService.UserExistsAsync(id))
                {
                    _logger.LogWarning("Attempted to update non-existent user with ID: {UserId}", id);
                    return NotFound($"User with ID {id} not found");
                }

                // Check if email is being changed and if it already exists
                if (!string.IsNullOrEmpty(updateUserDto.Email) && 
                    await _userService.EmailExistsAsync(updateUserDto.Email, id))
                {
                    _logger.LogWarning("Attempted to update user with existing email: {Email}", updateUserDto.Email);
                    return BadRequest("A user with this email already exists");
                }

                var user = await _userService.UpdateUserAsync(id, updateUserDto);
                if (user == null)
                {
                    _logger.LogWarning("User update returned null for ID: {UserId}", id);
                    return NotFound($"User with ID {id} not found");
                }

                _logger.LogInformation("User updated successfully with ID: {UserId}", user.Id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user with ID {UserId}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }

        /// <summary>
        /// Delete a user (soft delete - sets IsActive to false)
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>No content</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                if (!await _userService.UserExistsAsync(id))
                {
                    return NotFound($"User with ID {id} not found");
                }

                var result = await _userService.DeleteUserAsync(id);
                if (!result)
                {
                    return NotFound($"User with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user with ID {UserId}", id);
                return StatusCode(500, "An error occurred while processing your request");
            }
        }
    }
}

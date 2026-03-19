using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;
using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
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
        /// Get all users
        /// </summary>
        /// <returns>List of users</returns>
        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<UserResponseDto>))]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetAllUsers()
        {
            try
            {
                _logger.LogInformation("Getting all users");
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting all users");
                return StatusCode(500, new { error = "Internal server error occurred" });
            }
        }

        /// <summary>
        /// Get a specific user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(200, Type = typeof(UserResponseDto))]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<UserResponseDto>> GetUser(int id)
        {
            _logger.LogInformation("Getting user with ID: {UserId}", id);
            
            // Service layer handles validation and exceptions
            // Global exception handler will catch ValidationException for invalid IDs
            var user = await _userService.GetUserByIdAsync(id);
            
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", id);
                return NotFound(new { error = $"User with ID {id} not found" });
            }

            return Ok(user);
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        /// <param name="createUserDto">User details</param>
        /// <returns>Created user</returns>
        [HttpPost]
        [ProducesResponseType(201, Type = typeof(UserResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<UserResponseDto>> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            // Model validation is automatically handled by ModelState
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Creating new user with email: {Email}", createUserDto.Email);
            
            // Service layer handles validation, duplicate checking, and exceptions
            // Global exception handler will catch and handle custom exceptions
            var createdUser = await _userService.CreateUserAsync(createUserDto);
            
            return CreatedAtAction(
                nameof(GetUser), 
                new { id = createdUser.Id }, 
                createdUser);
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateUserDto">Updated user details</param>
        /// <returns>Updated user</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(200, Type = typeof(UserResponseDto))]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<ActionResult<UserResponseDto>> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "Invalid user ID" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if user exists
                var userExists = await _userService.UserExistsAsync(id);
                if (!userExists)
                {
                    return NotFound(new { error = $"User with ID {id} not found" });
                }

                // Check if email is being updated and if it conflicts with another user
                if (!string.IsNullOrWhiteSpace(updateUserDto.Email))
                {
                    var currentUser = await _userService.GetUserByIdAsync(id);
                    if (currentUser != null && !currentUser.Email.Equals(updateUserDto.Email, StringComparison.OrdinalIgnoreCase))
                    {
                        var emailExists = await _userService.UserExistsByEmailAsync(updateUserDto.Email);
                        if (emailExists)
                        {
                            return Conflict(new { error = "A user with this email already exists" });
                        }
                    }
                }

                _logger.LogInformation("Updating user with ID: {UserId}", id);
                var updatedUser = await _userService.UpdateUserAsync(id, updateUserDto);
                
                if (updatedUser == null)
                {
                    return NotFound(new { error = $"User with ID {id} not found" });
                }

                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating user with ID: {UserId}", id);
                return StatusCode(500, new { error = "Internal server error occurred" });
            }
        }

        /// <summary>
        /// Delete a user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { error = "Invalid user ID" });
                }

                _logger.LogInformation("Deleting user with ID: {UserId}", id);
                var deleted = await _userService.DeleteUserAsync(id);
                
                if (!deleted)
                {
                    _logger.LogWarning("User with ID {UserId} not found for deletion", id);
                    return NotFound(new { error = $"User with ID {id} not found" });
                }

                _logger.LogInformation("User with ID {UserId} successfully deleted", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user with ID: {UserId}", id);
                return StatusCode(500, new { error = "Internal server error occurred" });
            }
        }

        /// <summary>
        /// Check if a user exists by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>Existence status</returns>
        [HttpHead("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult> UserExists(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest();
                }

                var exists = await _userService.UserExistsAsync(id);
                return exists ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking if user exists with ID: {UserId}", id);
                return StatusCode(500);
            }
        }

        /// <summary>
        /// Get users by department
        /// </summary>
        /// <param name="department">Department name</param>
        /// <returns>List of users in the department</returns>
        [HttpGet("department/{department}")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<UserResponseDto>))]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsersByDepartment(string department)
        {
            try
            {
                _logger.LogInformation("Getting users by department: {Department}", department);
                var allUsers = await _userService.GetAllUsersAsync();
                var filteredUsers = allUsers.Where(u => 
                    !string.IsNullOrWhiteSpace(u.Department) && 
                    u.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
                    
                return Ok(filteredUsers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting users by department: {Department}", department);
                return StatusCode(500, new { error = "Internal server error occurred" });
            }
        }

        /// <summary>
        /// Get active users only
        /// </summary>
        /// <returns>List of active users</returns>
        [HttpGet("active")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<UserResponseDto>))]
        public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetActiveUsers()
        {
            try
            {
                _logger.LogInformation("Getting active users");
                var allUsers = await _userService.GetAllUsersAsync();
                var activeUsers = allUsers.Where(u => u.IsActive);
                
                return Ok(activeUsers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting active users");
                return StatusCode(500, new { error = "Internal server error occurred" });
            }
        }
    }
}
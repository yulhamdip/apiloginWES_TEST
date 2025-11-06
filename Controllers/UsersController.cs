// Controllers/UsersController.cs
using apiloginWES_TEST.Models;
using Microsoft.AspNetCore.Mvc;
using apiloginWES_TEST.Services;

namespace UserManagementApi.Controllers
{
    [ApiController]
    [Route("api/users-trial")]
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching users");
                _logger.LogInformation("Returning 500 Internal Server Error");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        /// <summary>
        /// Get user by username
        /// </summary>
        /// <param name="username">Username to find</param>
        /// <returns>User information</returns>
        [HttpGet("{username}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<User>> GetUser(string username)
        {
            var user = await _userService.GetUserByUsernameAsync(username);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        /// <summary>
        /// Login user
        /// </summary>
        /// <param name="loginRequest">Login credentials</param>
        /// <returns>Login response with user information</returns>
        /// <remarks>
        /// Sample request:
        ///     POST /api/users-trial/login
        ///     {
        ///         "username": "user1",
        ///         "password": "password1"
        ///     }
        ///     
        ///     OR login with email:
        ///     {
        ///         "email": "user1@example.com",
        ///         "password": "password1"
        ///     }
        /// </remarks>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest loginRequest)
        {
            // Validate input - at least one of username or email must be provided
            var identifier = !string.IsNullOrEmpty(loginRequest.Username) ? loginRequest.Username : loginRequest.Email;

            if (string.IsNullOrEmpty(identifier) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest(new LoginResponse
                {
                    Success = false,
                    Message = "Username/Email and password are required"
                });
            }

            // Validate user credentials (will check both username and email)
            var user = await _userService.ValidateUserAsync(identifier, loginRequest.Password);

            if (user == null)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Invalid credentials"

                });
            }
            // Create response without password
            var userResponse = new User
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Password = "" // Don't return password in response
                //disni adalah password
            };
            return Ok(new LoginResponse
            {
                Success = true,
                Message = "Login successful",
                User = userResponse,
                Token = GenerateToken(user)// You can implement JWT token here
            });
        }

        /// <summary>
        /// Generate a simple token (you can replace this with JWT)
        /// </summary>
        /// <param name="user">User to generate token for</param>
        /// <returns>Token string</returns>
        private string GenerateToken(User user)
        {
            // Simple token generation - in production use JWT
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{user.Username}:{user.Role}:{timestamp}"));
        }

        /// <summary>
        /// Replace entire user list
        /// </summary>
        /// <param name="users">Updated list of users</param>
        /// <returns>Success status</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateAllUsers(List<User> users)
        {
            if (users == null || !users.Any())
            {
                return BadRequest("User list cannot be empty");
            }

            var result = await _userService.SaveUsersAsync(users);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to save users");
            }

            return Ok(new { success = true });
        }

        /// <summary>
        /// Add a new user
        /// </summary>
        /// <param name="user">User to add</param>
        /// <returns>Created user</returns>
        [HttpPost("add")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<User>> AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
            {
                return BadRequest("Username and password are required");
            }

            if (await _userService.GetUserByUsernameAsync(user.Username) != null)
            {
                return Conflict("Username already exists");
            }

            var result = await _userService.AddUserAsync(user);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to add user");
            }

            return CreatedAtAction(nameof(GetUser), new { username = user.Username }, user);
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="username">Username to update</param>
        /// <param name="user">Updated user information</param>
        /// <returns>Success status</returns>
        [HttpPut("{username}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser(string username, User user)
        {
            if (username != user.Username)
            {
                return BadRequest("Username in URL must match user object");
            }

            var existingUser = await _userService.GetUserByUsernameAsync(username);
            if (existingUser == null)
            {
                return NotFound();
            }

            var result = await _userService.UpdateUserAsync(username, user);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to update user");
            }

            return Ok(new { success = true });
        }

        /// <summary>
        /// Delete a user
        /// </summary>
        /// <param name="username">Username to delete</param>
        /// <returns>Success status</returns>
        [HttpDelete("{username}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(string username)
        {
            var existingUser = await _userService.GetUserByUsernameAsync(username);
            if (existingUser == null)
            {
                return NotFound();
            }
            var result = await _userService.DeleteUserAsync(username);
            if (!result)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete user");
            }
            return Ok(new { success = true });
        }
    }
}
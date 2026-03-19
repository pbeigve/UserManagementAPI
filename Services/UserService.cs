using UserManagementAPI.Models;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace UserManagementAPI.Services
{
    // Custom exceptions for better error handling
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(int id) : base($"User with ID {id} not found.") { }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email) : base($"User with email {email} already exists.") { }
    }

    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }

    public class UserService : IUserService
    {
        // Thread-safe collection for better performance and concurrency
        private static readonly ConcurrentDictionary<int, User> _users = new();
        private static int _nextId = 1;
        private readonly ILogger<UserService> _logger;

        public UserService(ILogger<UserService> logger)
        {
            _logger = logger;
            InitializeUsers();
        }

        private void InitializeUsers()
        {
            if (_users.IsEmpty)
            {
                var initialUsers = new List<User>
                {
                    new User
                    {
                        Id = 1,
                        FirstName = "John",
                        LastName = "Doe",
                        Email = "john.doe@example.com",
                        PhoneNumber = "+1-555-0101",
                        Department = "Engineering",
                        JobTitle = "Software Developer",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-30)
                    },
                    new User
                    {
                        Id = 2,
                        FirstName = "Jane",
                        LastName = "Smith",
                        Email = "jane.smith@example.com",
                        PhoneNumber = "+1-555-0102",
                        Department = "Marketing",
                        JobTitle = "Marketing Manager",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-20)
                    },
                    new User
                    {
                        Id = 3,
                        FirstName = "Bob",
                        LastName = "Johnson",
                        Email = "bob.johnson@example.com",
                        PhoneNumber = "+1-555-0103",
                        Department = "Finance",
                        JobTitle = "Financial Analyst",
                        IsActive = false,
                        CreatedAt = DateTime.UtcNow.AddDays(-10)
                    }
                };

                foreach (var user in initialUsers)
                {
                    _users.TryAdd(user.Id, user);
                }
                _nextId = 4;
            }
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all users from service layer");
                
                // Use Values property for better performance with ConcurrentDictionary
                var users = _users.Values
                    .OrderBy(u => u.Id) // Consistent ordering
                    .Select(MapToResponseDto)
                    .ToList();

                _logger.LogInformation("Successfully retrieved {UserCount} users", users.Count);
                return await Task.FromResult<IEnumerable<UserResponseDto>>(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving all users");
                throw new InvalidOperationException("Failed to retrieve users", ex);
            }
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            try
            {
                ValidateUserId(id);
                
                _logger.LogInformation("Retrieving user with ID: {UserId}", id);
                
                // Direct dictionary lookup for O(1) performance
                if (_users.TryGetValue(id, out var user))
                {
                    _logger.LogDebug("User found with ID: {UserId}", id);
                    return await Task.FromResult(MapToResponseDto(user));
                }
                
                _logger.LogWarning("User not found with ID: {UserId}", id);
                return await Task.FromResult<UserResponseDto?>(null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving user with ID: {UserId}", id);
                throw new InvalidOperationException($"Failed to retrieve user with ID {id}", ex);
            }
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            try
            {
                // Enhanced validation
                ValidateCreateUserDto(createUserDto);
                
                // Check for duplicate email with case-insensitive comparison
                if (await UserExistsByEmailAsync(createUserDto.Email))
                {
                    throw new DuplicateEmailException(createUserDto.Email);
                }

                _logger.LogInformation("Creating new user with email: {Email}", createUserDto.Email);
                
                var user = new User
                {
                    Id = Interlocked.Increment(ref _nextId),
                    FirstName = SanitizeInput(createUserDto.FirstName),
                    LastName = SanitizeInput(createUserDto.LastName),
                    Email = createUserDto.Email.ToLowerInvariant().Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(createUserDto.PhoneNumber) ? null : SanitizeInput(createUserDto.PhoneNumber),
                    Department = string.IsNullOrWhiteSpace(createUserDto.Department) ? null : SanitizeInput(createUserDto.Department),
                    JobTitle = string.IsNullOrWhiteSpace(createUserDto.JobTitle) ? null : SanitizeInput(createUserDto.JobTitle),
                    IsActive = createUserDto.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = null
                };

                // Thread-safe addition
                if (!_users.TryAdd(user.Id, user))
                {
                    throw new InvalidOperationException($"Failed to create user with ID {user.Id}");
                }

                _logger.LogInformation("Successfully created user with ID: {UserId}", user.Id);
                return await Task.FromResult(MapToResponseDto(user));
            }
            catch (Exception ex) when (!(ex is DuplicateEmailException || ex is ValidationException))
            {
                _logger.LogError(ex, "Error occurred while creating user with email: {Email}", createUserDto.Email);
                throw new InvalidOperationException("Failed to create user", ex);
            }
        }

        public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            try
            {
                ValidateUserId(id);
                ValidateUpdateUserDto(updateUserDto);

                _logger.LogInformation("Updating user with ID: {UserId}", id);

                // Check if user exists
                if (!_users.TryGetValue(id, out var existingUser))
                {
                    _logger.LogWarning("User not found for update with ID: {UserId}", id);
                    throw new UserNotFoundException(id);
                }

                // Check for email conflict if email is being updated
                if (!string.IsNullOrWhiteSpace(updateUserDto.Email))
                {
                    var normalizedNewEmail = updateUserDto.Email.ToLowerInvariant().Trim();
                    if (!existingUser.Email.Equals(normalizedNewEmail, StringComparison.OrdinalIgnoreCase))
                    {
                        if (await UserExistsByEmailAsync(normalizedNewEmail))
                        {
                            throw new DuplicateEmailException(normalizedNewEmail);
                        }
                    }
                }

                // Create updated user with only provided fields changed
                var updatedUser = new User
                {
                    Id = existingUser.Id,
                    FirstName = string.IsNullOrWhiteSpace(updateUserDto.FirstName) ? existingUser.FirstName : SanitizeInput(updateUserDto.FirstName),
                    LastName = string.IsNullOrWhiteSpace(updateUserDto.LastName) ? existingUser.LastName : SanitizeInput(updateUserDto.LastName),
                    Email = string.IsNullOrWhiteSpace(updateUserDto.Email) ? existingUser.Email : updateUserDto.Email.ToLowerInvariant().Trim(),
                    PhoneNumber = updateUserDto.PhoneNumber ?? existingUser.PhoneNumber,
                    Department = updateUserDto.Department ?? existingUser.Department,
                    JobTitle = updateUserDto.JobTitle ?? existingUser.JobTitle,
                    IsActive = updateUserDto.IsActive ?? existingUser.IsActive,
                    CreatedAt = existingUser.CreatedAt,
                    UpdatedAt = DateTime.UtcNow
                };

                // Thread-safe update
                if (!_users.TryUpdate(id, updatedUser, existingUser))
                {
                    throw new InvalidOperationException($"Failed to update user with ID {id} due to concurrent modification");
                }

                _logger.LogInformation("Successfully updated user with ID: {UserId}", id);
                return await Task.FromResult(MapToResponseDto(updatedUser));
            }
            catch (Exception ex) when (!(ex is UserNotFoundException || ex is DuplicateEmailException || ex is ValidationException))
            {
                _logger.LogError(ex, "Error occurred while updating user with ID: {UserId}", id);
                throw new InvalidOperationException($"Failed to update user with ID {id}", ex);
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                ValidateUserId(id);
                
                _logger.LogInformation("Deleting user with ID: {UserId}", id);
                
                var removed = _users.TryRemove(id, out var deletedUser);
                
                if (removed && deletedUser != null)
                {
                    _logger.LogInformation("Successfully deleted user with ID: {UserId}, Email: {Email}", id, deletedUser.Email);
                }
                else
                {
                    _logger.LogWarning("User not found for deletion with ID: {UserId}", id);
                }
                
                return await Task.FromResult(removed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting user with ID: {UserId}", id);
                throw new InvalidOperationException($"Failed to delete user with ID {id}", ex);
            }
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            try
            {
                ValidateUserId(id);
                var exists = _users.ContainsKey(id);
                _logger.LogDebug("User existence check for ID {UserId}: {Exists}", id, exists);
                return await Task.FromResult(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking user existence for ID: {UserId}", id);
                throw new InvalidOperationException($"Failed to check user existence for ID {id}", ex);
            }
        }

        public async Task<bool> UserExistsByEmailAsync(string email)
        {
            try
            {
                ValidateEmail(email);
                
                var normalizedEmail = email.ToLowerInvariant().Trim();
                var exists = _users.Values.Any(u => u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase));
                
                _logger.LogDebug("User existence check for email {Email}: {Exists}", email, exists);
                return await Task.FromResult(exists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while checking user existence for email: {Email}", email);
                throw new InvalidOperationException($"Failed to check user existence for email {email}", ex);
            }
        }

        // Enhanced validation methods
        private void ValidateUserId(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException($"User ID must be a positive integer. Provided: {id}");
            }
        }

        private void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ValidationException("Email address is required and cannot be empty.");
            }

            if (email.Length > 255)
            {
                throw new ValidationException("Email address cannot exceed 255 characters.");
            }

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
            if (!emailRegex.IsMatch(email))
            {
                throw new ValidationException($"Invalid email format: {email}");
            }
        }

        private void ValidateCreateUserDto(CreateUserDto dto)
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);
            
            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(vr => vr.ErrorMessage));
                throw new ValidationException($"Validation failed: {errors}");
            }

            // Additional business logic validation
            ValidateNames(dto.FirstName, dto.LastName);
            ValidateEmail(dto.Email);
            
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                ValidatePhoneNumber(dto.PhoneNumber);
            }
        }

        private void ValidateUpdateUserDto(UpdateUserDto dto)
        {
            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(dto);
            
            if (!Validator.TryValidateObject(dto, context, validationResults, true))
            {
                var errors = string.Join("; ", validationResults.Select(vr => vr.ErrorMessage));
                throw new ValidationException($"Validation failed: {errors}");
            }

            // Additional business logic validation for non-null fields
            if (!string.IsNullOrWhiteSpace(dto.FirstName) && !string.IsNullOrWhiteSpace(dto.LastName))
            {
                ValidateNames(dto.FirstName, dto.LastName);
            }
            
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                ValidateEmail(dto.Email);
            }
            
            if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                ValidatePhoneNumber(dto.PhoneNumber);
            }
        }

        private void ValidateNames(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                throw new ValidationException("First name and last name are required.");
            }

            if (firstName.Length < 2 || lastName.Length < 2)
            {
                throw new ValidationException("First name and last name must be at least 2 characters long.");
            }

            var nameRegex = new Regex(@"^[a-zA-Z\s'-]+$", RegexOptions.Compiled);
            if (!nameRegex.IsMatch(firstName) || !nameRegex.IsMatch(lastName))
            {
                throw new ValidationException("Names can only contain letters, spaces, hyphens, and apostrophes.");
            }
        }

        private void ValidatePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return;

            // Allow various phone number formats
            var phoneRegex = new Regex(@"^[\+]?[1-9][\d\s\-\(\)\.]{7,15}$", RegexOptions.Compiled);
            if (!phoneRegex.IsMatch(phoneNumber.Trim()))
            {
                throw new ValidationException($"Invalid phone number format: {phoneNumber}");
            }
        }

        private string SanitizeInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Basic sanitization: trim and remove dangerous characters
            return input.Trim()
                       .Replace("<", "&lt;")
                       .Replace(">", "&gt;")
                       .Replace("\"", "&quot;")
                       .Replace("'", "&#x27;")
                       .Replace("&", "&amp;");
        }

        private UserResponseDto MapToResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Department = user.Department,
                JobTitle = user.JobTitle,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                FullName = user.FullName
            };
        }
    }
}
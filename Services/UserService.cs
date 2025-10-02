using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> _users;
        private readonly object _lock = new object();
        private int _nextId = 1;

        public UserService()
        {
            _users = new List<User>
            {
                new User
                {
                    Id = _nextId++,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@techhive.com",
                    PhoneNumber = "+1-555-0101",
                    Department = "Engineering",
                    Position = "Senior Developer",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@techhive.com",
                    PhoneNumber = "+1-555-0102",
                    Department = "HR",
                    Position = "HR Manager",
                    CreatedAt = DateTime.UtcNow.AddDays(-15),
                    IsActive = true
                },
                new User
                {
                    Id = _nextId++,
                    FirstName = "Mike",
                    LastName = "Johnson",
                    Email = "mike.johnson@techhive.com",
                    PhoneNumber = "+1-555-0103",
                    Department = "IT",
                    Position = "System Administrator",
                    CreatedAt = DateTime.UtcNow.AddDays(-7),
                    IsActive = true
                }
            };
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await Task.FromResult(_users.Where(u => u.IsActive));
        }

        public async Task<PagedResult<User>> GetUsersPagedAsync(int page, int pageSize)
        {
            var activeUsers = _users.Where(u => u.IsActive).ToList();
            var totalCount = activeUsers.Count;
            
            var pagination = new PaginationModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            var pagedUsers = activeUsers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return await Task.FromResult(new PagedResult<User>
            {
                Data = pagedUsers,
                Pagination = pagination
            });
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await Task.FromResult(_users.FirstOrDefault(u => u.Id == id && u.IsActive));
        }

        public async Task<User> CreateUserAsync(CreateUserDto createUserDto)
        {
            int newId;
            lock (_lock)
            {
                newId = _nextId++;
            }

            var user = new User
            {
                Id = newId,
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = createUserDto.Email.Trim().ToLowerInvariant(),
                PhoneNumber = createUserDto.PhoneNumber?.Trim(),
                Department = createUserDto.Department?.Trim(),
                Position = createUserDto.Position?.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            lock (_lock)
            {
                _users.Add(user);
            }

            return await Task.FromResult(user);
        }

        public async Task<User?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            User? user;
            lock (_lock)
            {
                user = _users.FirstOrDefault(u => u.Id == id && u.IsActive);
                if (user == null)
                    return null;

                if (!string.IsNullOrEmpty(updateUserDto.FirstName))
                    user.FirstName = updateUserDto.FirstName.Trim();
                
                if (!string.IsNullOrEmpty(updateUserDto.LastName))
                    user.LastName = updateUserDto.LastName.Trim();
                
                if (!string.IsNullOrEmpty(updateUserDto.Email))
                    user.Email = updateUserDto.Email.Trim().ToLowerInvariant();
                
                if (updateUserDto.PhoneNumber != null)
                    user.PhoneNumber = string.IsNullOrEmpty(updateUserDto.PhoneNumber) ? null : updateUserDto.PhoneNumber.Trim();
                
                if (updateUserDto.Department != null)
                    user.Department = string.IsNullOrEmpty(updateUserDto.Department) ? null : updateUserDto.Department.Trim();
                
                if (updateUserDto.Position != null)
                    user.Position = string.IsNullOrEmpty(updateUserDto.Position) ? null : updateUserDto.Position.Trim();
                
                if (updateUserDto.IsActive.HasValue)
                    user.IsActive = updateUserDto.IsActive.Value;

                user.UpdatedAt = DateTime.UtcNow;
            }
            
            return await Task.FromResult(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id && u.IsActive);
            if (user == null)
                return false;

            user.IsActive = false;
            user.UpdatedAt = DateTime.UtcNow;
            
            return await Task.FromResult(true);
        }

        public async Task<bool> UserExistsAsync(int id)
        {
            return await Task.FromResult(_users.Any(u => u.Id == id && u.IsActive));
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await Task.FromResult(_users.Any(u => 
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && 
                u.IsActive && 
                (excludeId == null || u.Id != excludeId)));
        }
    }
}

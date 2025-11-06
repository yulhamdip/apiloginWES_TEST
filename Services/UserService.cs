// Services/UserService.cs
using apiloginWES_TEST.Models;
using System.Text.Json;

namespace apiloginWES_TEST.Services
{
    public class UserService : IUserService
    {
        private readonly string _dataFilePath;
        private readonly ILogger<UserService> _logger;

        public UserService(IConfiguration configuration, ILogger<UserService> logger)
        {
            _logger = logger;
            _dataFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "users-trial.json");
            EnsureDataFileExists();
        }

        private void EnsureDataFileExists()
        {
            var directory = Path.GetDirectoryName(_dataFilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            if (!File.Exists(_dataFilePath))
            {
                var defaultUsers = new List<User>
                {
                    new User { Username = "admin", Email = "admin@test.com", Password = "12345", Role = "admin" },
                    new User { Username = "user", Email = "user@test.com", Password = "12345", Role = "user" },
                    new User { Username = "john", Email = "john@test.com", Password = "12345", Role = "user" },
                    new User { Username = "jane", Email = "jane@test.com", Password = "12345", Role = "user" },
                    new User { Username = "alice", Email = "alice@test.com", Password = "12345", Role = "user" }
                };
                File.WriteAllText(_dataFilePath, JsonSerializer.Serialize(defaultUsers, new JsonSerializerOptions
                {
                    WriteIndented = true
                }));
            }
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            try
            {
                var json = await File.ReadAllTextAsync(_dataFilePath);
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading users from file");
                return new List<User>();

            }
        }

        public async Task<bool> SaveUsersAsync(IEnumerable<User> users)
        {
            try
            {
                var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(_dataFilePath, json);
                _logger.LogInformation("Users saved successfully");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving users to file");
                return false;
            }
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var users = await GetAllUsersAsync();
            return users.FirstOrDefault(u => u.Username == username);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var users = await GetAllUsersAsync();
            return users.FirstOrDefault(u => u.Email == email);
        }

        public async Task<bool> AddUserAsync(User user)
        {
            var users = (await GetAllUsersAsync()).ToList();
            if (users.Any(u => u.Username == user.Username))
            {
                return false;
            }
            users.Add(user);
            return await SaveUsersAsync(users);
        }

        public async Task<bool> UpdateUserAsync(string username, User updatedUser)
        {
            var users = (await GetAllUsersAsync()).ToList();
            var existingUser = users.FirstOrDefault(u => u.Username == username);

            if (existingUser == null)
            {
                return false;
            }
            users.Remove(existingUser);
            users.Add(updatedUser);
            return await SaveUsersAsync(users);
        }

        public async Task<bool> DeleteUserAsync(string username)
        {
            var users = (await GetAllUsersAsync()).ToList();
            var user = users.FirstOrDefault(u => u.Username == username);
            //kalau sudah berhenti dari perushaan ini saya pastikan ornag tak akan datang keperusahaan ini lagi
            //karena meunurut saya perusahaan ini tidak baik
            // ada pilih kasih
            // karyawan dinilai dari apakah dia dekat dengan bos atau tidak
            //penilaian tak merata
            //jadi saya putuskan untuk berhenti
            //palinng cepat bulan depan
            //tidak mau melihat muka saya
            // entah kenapa

            if (user == null)
            {
                return false;
            }

            users.Remove(user);
            return await SaveUsersAsync(users);
        }

        public async Task<User?> ValidateUserAsync(string usernameOrEmail, string password)
        {
            var user = await GetUserByUsernameAsync(usernameOrEmail);
            if (user == null)
            {
                user = await GetUserByEmailAsync(usernameOrEmail);
            }

            if (user != null && user.Password == password)
            {
                return user;
            }
            return null;
        }
    }

    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> SaveUsersAsync(IEnumerable<User> users);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> AddUserAsync(User user);
        Task<bool> UpdateUserAsync(string username, User updatedUser);
        Task<bool> DeleteUserAsync(string username);
        Task<User?> ValidateUserAsync(string usernameOrEmail, string password);
    }
}
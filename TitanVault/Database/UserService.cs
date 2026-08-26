using System.Collections.Generic;
using System.Threading.Tasks;
using TitanVault.Models;

namespace TitanVault.Database
{
    public class User
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; } // упрощённо
        public string Name { get; set; }
        public string Provider { get; set; }
        public string ProviderUserId { get; set; }
    }

    public class UserService
    {
        private static List<User> _users = new List<User>();

        public Task<User> FindByEmailOrPhoneAsync(string login)
        {
            var user = _users.Find(u => u.Email == login || u.Phone == login);
            return Task.FromResult(user);
        }

        public Task<User> FindByProviderAsync(string provider, string providerUserId)
        {
            var user = _users.Find(u => u.Provider == provider && u.ProviderUserId == providerUserId);
            return Task.FromResult(user);
        }

        public Task CreateUserAsync(User user)
        {
            user.Id = System.Guid.NewGuid().ToString();
            _users.Add(user);
            return Task.CompletedTask;
        }
    }
}
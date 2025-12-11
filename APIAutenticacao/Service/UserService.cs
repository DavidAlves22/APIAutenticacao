using APIAutenticacao.Models;

namespace APIAutenticacao.Service
{
    public class UserService
    {
        private readonly List<User> _users = new List<User>
        {
            new User { Id = 1, Username = "admin", Password = "123", Role = "Admin" },
            new User { Id = 2, Username = "user", Password = "123", Role = "User" }
        };

        public User? GetUser(string username, string password)
        {
            return _users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public User? GetUserByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username == username);
        }
    }
}

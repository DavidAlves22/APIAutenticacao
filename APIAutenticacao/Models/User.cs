namespace APIAutenticacao.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // Em um cenário real, o password seria hashed
        public string Role { get; set; }
    }
}

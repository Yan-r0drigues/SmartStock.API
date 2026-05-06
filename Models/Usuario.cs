namespace SmartStock.API.Models
{
    public class Usuario
    {
        protected Usuario() { }

        public Usuario(string username, string email, string passwordHash)
        {
            Id = Guid.NewGuid();
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
        }

        public Guid Id { get; init; }
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }

    }
}

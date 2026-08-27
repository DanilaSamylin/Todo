namespace Entities
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public UserModel()
        {
            CreatedAt = DateTime.Now;
        }

        public UserModel(string name, string email, string password)
        {
            Name = name;
            Email = email;
            Password = password;
            CreatedAt = DateTime.Now;
        }
    }

}

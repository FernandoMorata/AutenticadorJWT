namespace AutenticadorJWT.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? Pass { get; set; }
        public int AccessLevel { get; set; }
        public string? Name { get; set; }
        public bool Active { get; set; }
    }
}

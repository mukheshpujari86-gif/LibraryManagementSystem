namespace LibraryManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }                 // Primary key
        public string Username { get; set; } = "";  // Login username
        public string Email { get; set; } = "";     // User email
        public string PasswordHash { get; set; } = ""; // Hashed password
        public string Role { get; set; } = "User";  // Role (Admin/User)
    }
}

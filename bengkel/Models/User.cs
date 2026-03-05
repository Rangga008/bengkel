namespace bengkel.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string NamaLengkap { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telepon { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
    }

    public static class UserRole
    {
        public const string Owner = "Owner";
        public const string Admin = "Admin";
        public const string Kasir = "Kasir";
    }
}

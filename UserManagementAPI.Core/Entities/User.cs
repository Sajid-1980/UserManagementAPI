namespace UserManagementAPI.Core.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = new byte[32];
        public byte[] PasswordSalt { get; set; } = new byte[32]; 
        public string? PhoneNumber { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}

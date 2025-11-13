using System.ComponentModel.DataAnnotations;

namespace SkinCareBooking.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = "user"; // user, admin, doctor

        [Required]
        [Phone]
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

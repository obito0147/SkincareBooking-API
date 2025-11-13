namespace SkinCareBooking.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int ServiceId { get; set; }
        public Service? Service { get; set; }
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
        public DateTime Date { get; set; }
        public string TimeSlot { get; set; } = null!; // e.g. "09:30"
        public string Status { get; set; } = "pending"; // pending, approved, completed, cancelled
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

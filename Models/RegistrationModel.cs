using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class RegistrationModel
    {
        public int Id { get; set; }

        public int EventId { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "You can reserve between 1 and 10 tickets.")]
        public int TicketCount { get; set; } = 1;

        [StringLength(200, ErrorMessage = "Special requests cannot exceed 200 characters.")]
        public string Notes { get; set; } = string.Empty;

        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        public bool IsCheckedIn { get; set; } = false;
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGasApp.Blazor.Data
{
    public enum NotificationType
    {
        System,
        Approval,
        Rejection,
        Deadline
    }

    public class Notification
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public NotificationType Type { get; set; }

        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public string CustomerId { get; set; } = string.Empty;

        [ForeignKey(nameof(CustomerId))]
        public ApplicationUser Customer { get; set; } = null!;

        public Guid? RelatedReadingId { get; set; }

        [ForeignKey(nameof(RelatedReadingId))]
        public Reading? RelatedReading { get; set; }
    }
}

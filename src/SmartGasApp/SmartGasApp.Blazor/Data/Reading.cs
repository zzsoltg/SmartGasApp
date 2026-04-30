using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGasApp.Blazor.Data;

    public enum ReadingStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Reading
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime ReadingDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Value { get; set; }

        [Required]
        public ReadingStatus Status { get; set; }

        [MaxLength(1000)]
        public string? Note { get; set; }

        [Required]
        public Guid GasMeterId { get; set; }

        [ForeignKey(nameof(GasMeterId))]
        public GasMeter GasMeter { get; set; } = null!;

        [Required]
        public string SubmitterId { get; set; } = String.Empty;

        [ForeignKey(nameof(SubmitterId))]
        public ApplicationUser Submitter { get; set; } = null!;

        public Invoice? Invoice { get; set; }
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }

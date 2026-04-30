using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartGasApp.Blazor.Data
{
    public class Invoice
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime PeriodStart { get; set; }

        [Required]
        public DateTime PeriodEnd { get; set; }

        [Required]
        public bool IsPaid { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Consumption { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [MaxLength(500)]
        public string? PdfUrl { get; set; }

        [Required]
        public Guid ReadingId { get; set; }

        [ForeignKey(nameof(ReadingId))]
        public Reading Reading { get; set; } = null!;

        [Required]
        public Guid GasMeterId { get; set; }

        [ForeignKey(nameof(GasMeterId))]
        public GasMeter GasMeter { get; set; } = null!;
    }
}

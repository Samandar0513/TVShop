using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TVShop.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int TelevisionId { get; set; }

        [Required]
        [StringLength(50)]
        public string BookingCode { get; set; } // BK-20240315-001

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TVPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DepositAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingAmount { get; set; }

        [Required]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled, Expired

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime? CompletedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("TelevisionId")]
        public Television Television { get; set; }

        // Helper properties
        [NotMapped]
        public bool IsExpired => DateTime.Now > ExpiryDate && Status == "Pending";

        [NotMapped]
        public int DaysRemaining
        {
            get
            {
                var days = (ExpiryDate - DateTime.Now).Days;
                return days > 0 ? days : 0;
            }
        }
    }
}

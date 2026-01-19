using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TVShop.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CartId { get; set; }

        [Required]
        public int TelevisionId { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Miqdor 1 dan 100 gacha bo'lishi kerak")]
        public int Quantity { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        [ForeignKey("CartId")]
        public Cart Cart { get; set; }

        [ForeignKey("TelevisionId")]
        public Television Television { get; set; }

        // Jami narx hisoblash
        [NotMapped]
        public decimal SubTotal
        {
            get
            {
                return UnitPrice * Quantity;
            }
        }
    }
}

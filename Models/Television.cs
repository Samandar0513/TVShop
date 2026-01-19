using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TVShop.Models
{
    public class Television
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Brand kiritish majburiy")]
        [StringLength(100)]
        public string Brand { get; set; } // Samsung, LG, Sony, va h.k.

        [Required(ErrorMessage = "Model nomi kiritish majburiy")]
        [StringLength(150)]
        public string ModelName { get; set; }

        [Required(ErrorMessage = "Ekran o'lchami kiritish majburiy")]
        public int ScreenSize { get; set; } // 32, 43, 55, 65, 75 inch

        [Required(ErrorMessage = "Ruxsat (Resolution) kiritish majburiy")]
        [StringLength(50)]
        public string Resolution { get; set; } // HD, Full HD, 4K, 8K

        [StringLength(50)]
        public string? SmartTV { get; set; } // Android TV, WebOS, Tizen, va h.k.

        [Required(ErrorMessage = "Narx kiritish majburiy")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; } // Chegirmali narx

        [Required]
        public int StockQuantity { get; set; } // Omborda mavjud miqdor

        [StringLength(1000)]
        public string? Description { get; set; } // TV haqida ma'lumot

        [StringLength(500)]
        public string? ImageUrl { get; set; } // TV rasmi

        public bool IsAvailable { get; set; } = true; // Sotuvda bormi?

        public bool IsFeatured { get; set; } = false; // Asosiy sahifada ko'rsatilsinmi?

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Qo'shimcha xususiyatlar
        [StringLength(50)]
        public string? HDRSupport { get; set; } // HDR10, Dolby Vision

        [StringLength(100)]
        public string? RefreshRate { get; set; } // 60Hz, 120Hz

        public int? HDMIPorts { get; set; } // HDMI portlar soni

        public int? USBPorts { get; set; } // USB portlar soni

        // Navigation Properties
        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}

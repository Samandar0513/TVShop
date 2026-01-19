using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TVShop.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ism kiritish majburiy")]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Familiya kiritish majburiy")]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email kiritish majburiy")]
        [EmailAddress(ErrorMessage = "Email formatini to'g'ri kiriting")]
        [StringLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefon raqam kiritish majburiy")]
        [Phone(ErrorMessage = "Telefon raqamini to'g'ri kiriting")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Parol kiritish majburiy")]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "User"; // "Admin" yoki "User"

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Computed property - database ga saqlanmaydi
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        // Navigation Properties
        public ICollection<Order> Orders { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public Cart? Cart { get; set; }
    }
}
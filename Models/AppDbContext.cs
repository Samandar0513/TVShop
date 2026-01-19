using Microsoft.EntityFrameworkCore;
using TVShop.Models;

namespace TVShop.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet lar - Database jadvallar
        public DbSet<User> Users { get; set; }
        public DbSet<Television> Televisions { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; } // YANGI QO'SHILDI

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User konfiguratsiyasi
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.PhoneNumber);
            });

            // Television konfiguratsiyasi
            modelBuilder.Entity<Television>(entity =>
            {
                entity.HasIndex(e => e.Brand);
                entity.HasIndex(e => e.IsAvailable);
                entity.HasIndex(e => e.IsFeatured);
            });

            // Cart - User relationship (One-to-One)
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // CartItem relationships
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Television)
                .WithMany(t => t.CartItems)
                .HasForeignKey(ci => ci.TelevisionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking relationships
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Television)
                .WithMany(t => t.Bookings)
                .HasForeignKey(b => b.TelevisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingCode)
                .IsUnique();

            // Order relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // OrderItem relationships
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Television)
                .WithMany(t => t.OrderItems)
                .HasForeignKey(oi => oi.TelevisionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment relationships
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Order)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.PaymentNumber)
                .IsUnique();

            // ContactMessage konfiguratsiyasi - YANGI QO'SHILDI
            modelBuilder.Entity<ContactMessage>(entity =>
            {
                entity.HasIndex(e => e.Email);
                entity.HasIndex(e => e.IsRead);
                entity.HasIndex(e => e.CreatedAt);
            });

            // Seed Data - Boshlang'ich ma'lumotlar
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Admin user yaratish
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@tvshop.com",
                    PhoneNumber = "+998901234567",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Role = "Admin",
                    Address = "Tashkent, Uzbekistan",
                    CreatedAt = DateTime.Now,
                    IsActive = true
                }
            );

            // Test Televizorlar
            modelBuilder.Entity<Television>().HasData(
                new Television
                {
                    Id = 1,
                    Brand = "Samsung",
                    ModelName = "QLED 4K Q60C",
                    ScreenSize = 55,
                    Resolution = "4K UHD",
                    SmartTV = "Tizen OS",
                    Price = 8500000,
                    DiscountPrice = 7999000,
                    StockQuantity = 15,
                    Description = "Quantum Dot texnologiyasi bilan ajoyib rang va yorqinlik",
                    ImageUrl = "/img/tvs/samsung-q60c.jpg",
                    IsAvailable = true,
                    IsFeatured = true,
                    HDRSupport = "HDR10+",
                    RefreshRate = "60Hz",
                    HDMIPorts = 3,
                    USBPorts = 2,
                    CreatedAt = DateTime.Now
                },
                new Television
                {
                    Id = 2,
                    Brand = "LG",
                    ModelName = "OLED C3",
                    ScreenSize = 65,
                    Resolution = "4K UHD",
                    SmartTV = "WebOS",
                    Price = 15500000,
                    DiscountPrice = 14999000,
                    StockQuantity = 8,
                    Description = "OLED ekran, mukammal qora rang va cheksiz kontrast",
                    ImageUrl = "/img/tvs/lg-oled-c3.jpg",
                    IsAvailable = true,
                    IsFeatured = true,
                    HDRSupport = "Dolby Vision, HDR10",
                    RefreshRate = "120Hz",
                    HDMIPorts = 4,
                    USBPorts = 3,
                    CreatedAt = DateTime.Now
                },
                new Television
                {
                    Id = 3,
                    Brand = "Sony",
                    ModelName = "Bravia XR X90L",
                    ScreenSize = 75,
                    Resolution = "4K UHD",
                    SmartTV = "Google TV",
                    Price = 18900000,
                    StockQuantity = 5,
                    Description = "Cognitive Processor XR bilan tabiiy tasvir va tovush",
                    ImageUrl = "/img/tvs/sony-x90l.jpg",
                    IsAvailable = true,
                    IsFeatured = false,
                    HDRSupport = "Dolby Vision, HDR10",
                    RefreshRate = "120Hz",
                    HDMIPorts = 4,
                    USBPorts = 2,
                    CreatedAt = DateTime.Now
                }
            );
        }
    }
}
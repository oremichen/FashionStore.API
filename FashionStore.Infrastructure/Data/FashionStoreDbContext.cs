using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FashionStore.Infrastructure.Data
{
    public class FashionStoreDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public FashionStoreDbContext(DbContextOptions<FashionStoreDbContext> options) : base(options)
        {
        }

        public DbSet<Address> Addresses { get; set; }
        public DbSet<QueueEmailNotification> QueueEmailNotifications { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<FashionStore.Domain.Entities.Type> Types { get; set; }
        public DbSet<MainCarousel> MainCarousels { get; set; }
        public DbSet<PromotionBanner> PromotionBanners { get; set; }
        public DbSet<PromotionVideo> PromotionVideos { get; set; }
        public DbSet<ContactUsConfiguration> ContactUsConfigurations { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }
        public DbSet<ProductTagMapping> ProductTagMappings { get; set; }
        public DbSet<ProductVariantImage> ProductVariantImages { get; set; }
        public DbSet<ProductSize> ProductSizes { get; set; }
        public DbSet<ProductColor> ProductColors { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<InventoryReservation> InventoryReservations { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
        public DbSet<DeliveryZone> DeliveryZones { get; set; }
        public DbSet<DeliveryZoneLocation> DeliveryZoneLocations { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<DeliveryRate> DeliveryRates { get; set; }
        public DbSet<Activity> Activities { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(FashionStoreDbContext).Assembly);

            builder.Entity<Address>()
                .HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Deletes addresses when user is deleted

            builder.Entity<Address>().Property(address => address.Street).IsRequired(false);
            builder.Entity<Address>().Property(address => address.City).IsRequired(false);

            builder.Entity<Address>()
                .Property(address => address.Id)
                .HasMaxLength(50)
                .HasDefaultValueSql("gen_random_uuid()::text");

            builder.Entity<Address>()
                .HasIndex(a => a.UserId)
                .IsUnique()
                .HasFilter("\"IsMain\" = TRUE");

            builder.Entity<QueueEmailNotification>(entity =>
            {
                entity.ToTable("QueueEmailNotification");
                entity.Property(item => item.Id).HasDefaultValueSql("gen_random_uuid()");
            });

            builder.Entity<UserSession>(entity =>
            {
                entity.ToTable("UserSessions");
                entity.HasKey(session => session.Id);
                entity.Property(session => session.Id).HasMaxLength(50).HasDefaultValueSql("gen_random_uuid()::text");
                entity.Property(session => session.UserId).HasMaxLength(50).IsRequired();
                entity.Property(session => session.RefreshTokenHash).IsRequired();
                entity.Property(session => session.SecurityStamp).HasMaxLength(255).IsRequired();
                entity.Property(session => session.DeviceName).HasMaxLength(255);
                entity.Property(session => session.IpAddress).HasMaxLength(50);
                entity.Property(session => session.LastIpAddress).HasMaxLength(50);
                entity.HasIndex(session => session.UserId);
                entity.HasIndex(session => session.RefreshTokenHash).IsUnique();
                entity.HasOne(session => session.User).WithMany().HasForeignKey(session => session.UserId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

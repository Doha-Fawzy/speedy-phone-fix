using Microsoft.EntityFrameworkCore;
using SPEEDYPHONEFIX.v2.Domain.Entities;

namespace SPEEDYPHONEFIX.v2.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<SubCategory> SubCategories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<RepairPrice> RepairPrices { get; set; } = null!;
        public DbSet<ContactMessage> ContactMessages { get; set; } = null!;
        public DbSet<WeRepair> WeRepairs { get; set; } = null!;
        public DbSet<StudentRabatt> StudentDiscounts { get; set; } = null!;
        public DbSet<AdminUser> AdminUsers { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;

        // CMS Blog DbSets
        public DbSet<BlogCategory> BlogCategories { get; set; } = null!;
        public DbSet<BlogPost> BlogPosts { get; set; } = null!;

        // Dynamic SEO Management DbSet
        public DbSet<SeoRecord> SeoRecords { get; set; } = null!;

        // Customer Reviews DbSet
        public DbSet<Review> Reviews { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category -> SubCategory (One-to-Many)
            modelBuilder.Entity<Category>()
                .HasMany(c => c.SubCategories)
                .WithOne(sc => sc.Category)
                .HasForeignKey(sc => sc.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // SubCategory -> Product (One-to-Many)
            modelBuilder.Entity<SubCategory>()
                .HasMany(sc => sc.Products)
                .WithOne(p => p.SubCategory)
                .HasForeignKey(p => p.SubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product -> RepairPrice (One-to-Many)
            modelBuilder.Entity<Product>()
                .HasMany(p => p.RepairPrices)
                .WithOne(rp => rp.Product)
                .HasForeignKey(rp => rp.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category -> Product (One-to-Many direct relationship)
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================================
            // Blog CMS Configuration
            // ==========================================

            // BlogCategory Configuration & Indexes
            modelBuilder.Entity<BlogCategory>(entity =>
            {
                entity.HasIndex(c => c.SlugSv).HasDatabaseName("IX_BlogCategory_SlugSv");
                entity.HasIndex(c => c.SlugEn).HasDatabaseName("IX_BlogCategory_SlugEn");
            });

            // BlogPost Configuration, Relationship & Indexes
            modelBuilder.Entity<BlogPost>(entity =>
            {
                entity.HasOne(p => p.Category)
                    .WithMany(c => c.BlogPosts)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Indexes for high-performance slug queries & routing
                entity.HasIndex(p => p.SlugSv).HasDatabaseName("IX_BlogPost_SlugSv");
                entity.HasIndex(p => p.SlugEn).HasDatabaseName("IX_BlogPost_SlugEn");

                // Composite index for blog listing queries (filtering published articles by date)
                entity.HasIndex(p => new { p.IsPublished, p.CreationDate })
                    .HasDatabaseName("IX_BlogPost_IsPublished_CreationDate");
            });

            // ==========================================
            // SEO Management Configuration & Unique Index
            // ==========================================
            modelBuilder.Entity<SeoRecord>(entity =>
            {
                entity.HasIndex(e => e.SectionName)
                    .IsUnique()
                    .HasDatabaseName("IX_SeoRecord_SectionName");
            });

            // ==========================================
            // Customer Reviews Configuration & Index
            // ==========================================
            modelBuilder.Entity<Review>(entity =>
            {
                entity.ToTable("reviews_tbl");
                entity.HasIndex(r => new { r.IsApproved, r.CreatedAt })
                    .HasDatabaseName("IX_Reviews_IsApproved_CreatedAt");
            });
        }
    }
}


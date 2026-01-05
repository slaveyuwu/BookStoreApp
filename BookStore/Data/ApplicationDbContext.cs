using BookStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<BookModel> BookModels { get; set; }
        public DbSet<AuthorModel> Authors { get; set; }
        public DbSet<PublisherModel> Publishers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Book - Author relationship (one-to-many)
            modelBuilder.Entity<BookModel>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade); // If author is deleted, delete their books

            // Book - Publisher relationship (one-to-many)
            modelBuilder.Entity<BookModel>()
                .HasOne(b => b.Publisher)
                .WithMany(p => p.Books)
                .HasForeignKey(b => b.PublisherId)
                .OnDelete(DeleteBehavior.SetNull); // If publisher is deleted, set PublisherId to null

            // Additional configurations for string lengths
            modelBuilder.Entity<BookModel>()
                .Property(b => b.Title)
                .HasMaxLength(100);

            modelBuilder.Entity<AuthorModel>()
                .Property(a => a.FullName)
                .HasMaxLength(100);

            modelBuilder.Entity<AuthorModel>()
                .Property(a => a.Nationality)
                .HasMaxLength(50);

            modelBuilder.Entity<AuthorModel>()
                .Property(a => a.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<AuthorModel>()
                .Property(a => a.Website)
                .HasMaxLength(100);

            modelBuilder.Entity<PublisherModel>()
                .Property(p => p.Name)
                .HasMaxLength(50);

            modelBuilder.Entity<PublisherModel>()
                .Property(p => p.City)
                .HasMaxLength(50);

            modelBuilder.Entity<PublisherModel>()
                .Property(p => p.Country)
                .HasMaxLength(50);

            modelBuilder.Entity<PublisherModel>()
                .Property(p => p.Email)
                .HasMaxLength(100);

            modelBuilder.Entity<PublisherModel>()
                .Property(p => p.Website)
                .HasMaxLength(100);
        }
    }
}
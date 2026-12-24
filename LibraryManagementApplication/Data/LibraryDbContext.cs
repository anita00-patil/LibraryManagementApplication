using LibraryManagementApplication.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyModel;
using Library = LibraryManagementApplication.Models.Library;

namespace LibraryManagementApplication.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
        {
        }

        public DbSet<Book> Books => Set<Book>();

        public DbSet<Member> Members => Set<Member>();

        public DbSet<Library> Libraries => Set<Library>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Library - Books (One-to-Many)
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Library)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Library - Members (One-to-Many)
            modelBuilder.Entity<Member>()
                .HasOne(m => m.Library)
                .WithMany(l => l.Members)
                .HasForeignKey(m => m.LibraryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Book>()
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Book>()
               .Property(b => b.Author)
               .IsRequired()
               .HasMaxLength(150);

            modelBuilder.Entity<Member>()
                .Property(m => m.FullName)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Library>()
                .Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Library>()
                .Property(l => l.Address)
                .IsRequired()
                .HasMaxLength(300);
        }
    }
}

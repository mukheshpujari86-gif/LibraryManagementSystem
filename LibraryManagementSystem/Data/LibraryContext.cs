using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        // DbSets represent tables in SQL Server
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<User> Users { get; set; }  

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Book entity configuration
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
                entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
                entity.Property(b => b.Year).IsRequired();
                entity.Property(b => b.IsAvailable).HasDefaultValue(true);
            });

            // Member entity configuration
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Email).IsRequired().HasMaxLength(150);
            });

            // Loan entity configuration
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(l => l.Id);
                entity.HasOne<Book>()
                      .WithMany()
                      .HasForeignKey(l => l.BookId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Member>()
                      .WithMany()
                      .HasForeignKey(l => l.MemberId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(l => l.LoanDate).IsRequired();
            });

            // User entity configuration (for JWT auth)
            //modelBuilder.Entity<User>(entity =>
            //{
            //    entity.HasKey(u => u.Id);
            //    entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            //    entity.Property(u => u.PasswordHash).IsRequired();
            //    entity.Property(u => u.Role).HasDefaultValue("Member");
            //});
        }
    }
}

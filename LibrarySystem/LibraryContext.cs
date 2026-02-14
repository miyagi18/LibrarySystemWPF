using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        public LibraryContext()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=libdb;Username=postgres;Password=18");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Id).HasColumnName("book_id");
                entity.HasIndex(b => b.Title);
                entity.HasIndex(b => b.AuthorId);
                entity.HasIndex(b => b.GenreId);
                entity.Property(b => b.Title)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(b => b.PublishYear)
                    .IsRequired();

                entity.Property(b => b.ISBN)
                    .IsRequired()
                    .HasMaxLength(13);

                entity.HasIndex(b => b.ISBN)
                    .IsUnique();

                entity.Property(b => b.QuantityInStock)
                    .IsRequired();

                entity.HasOne(b => b.Author)
                    .WithMany(a => a.Books)
                    .HasForeignKey(b => b.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(b => b.Genre)
                    .WithMany(g => g.Books)
                    .HasForeignKey(b => b.GenreId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Id).HasColumnName("author_id");
                entity.Property(a => a.FirstName)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(a => a.LastName)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(a => a.Country)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(a => a.BirthDate)
                    .IsRequired()
                    .HasColumnType("timestamp without time zone");
            });

            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Name)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(g => g.Description)
                    .HasMaxLength(50);
            });
        }
    }
}
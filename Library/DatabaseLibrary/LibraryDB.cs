using GabrielasLibrary.Entities;
using Microsoft.EntityFrameworkCore;

namespace GabrielasLibrary.DatabaseLibrary;

public class LibraryDB:DbContext
{
    public LibraryDB(DbContextOptions<LibraryDB> options) : base(options){}

    public DbSet<Book> Books { get; set; } = null!;

    protected override void OnModelCreating (ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Book>()
            .Property(b => b.Author)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Book>()
            .Property(b => b.TypeBook)
            .HasConversion<string>()
            .IsRequired();

        modelBuilder.Entity<Book>()
            .Property(b => b.ReleaseDate)
            .IsRequired();
    }
}

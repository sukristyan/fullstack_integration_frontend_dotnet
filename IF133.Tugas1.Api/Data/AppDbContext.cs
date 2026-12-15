using IF133.Tugas1.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace IF133.Tugas1.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<User> Users { get; set; }

    // Data contoh yang masuk ke database saat migration dijalankan
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Laskar Pelangi", Author = "Andrea Hirata", ISBN = "9789793062792", Year = 2005 },
            new Book { Id = 2, Title = "Sang Pemimpi", Author = "Andrea Hirata", ISBN = "9793062924", Year = 2006 },
            new Book { Id = 3, Title = "Bumi Manusia", Author = "Pramoedya Ananta Toer", ISBN = "9789799731234", Year = 1980 }
        );
    }
}

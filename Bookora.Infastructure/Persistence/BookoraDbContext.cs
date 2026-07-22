using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bookora.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Bookora.Infrastructure.Persistence;

public class BookoraDbContext : DbContext
{
    public BookoraDbContext(DbContextOptions<BookoraDbContext> options)
        : base(options)
    {
    }
    public DbSet<User> Users { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Resource> Resources { get; set; }

    public DbSet<Booking> Bookings { get; set; }

    public DbSet<Payment> Payments { get; set; }

   public DbSet<NewsletterSubscription> NewsletterSubscriptions { get; set; }

    public DbSet<ContactMessage> ContactMessages { get; set; }

    public DbSet<Marquee> Marquees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Resource>()
            .Property(r => r.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Booking>()
            .Property(b => b.PriceAtBooking)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Booking>()
            .Property(b => b.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);
    }
}


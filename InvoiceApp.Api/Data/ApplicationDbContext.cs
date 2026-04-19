using InvoiceApp.Application.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class ApplicationDbContext(DbContextOptions options): DbContext(options)
{
    public DbSet<Invoice> Invoices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>().OwnsOne(i => i.ClientAddress);
        modelBuilder.Entity<Invoice>().OwnsOne(i => i.SenderAddress);
        
        modelBuilder.Entity<Invoice>().HasIndex(i => i.InvoiceCode).IsUnique();
    }
}


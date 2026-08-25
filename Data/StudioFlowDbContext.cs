using Microsoft.EntityFrameworkCore;
using StudioFlow.Models;
using System.IO;

namespace StudioFlow.Data;

public class StudioFlowDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<CashTransaction> CashTransactions => Set<CashTransaction>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<BankMovement> BankMovements => Set<BankMovement>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Settings> Settings { get; set; }
    public DbSet<Todo> Todos { get; set; }
    public DbSet<EmployeePayment> EmployeePayments => Set<EmployeePayment>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "StudioFlow");

            Directory.CreateDirectory(appDataPath);

            string databasePath = Path.Combine(appDataPath, "StudioFlow.db");

            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.ProductName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Unit)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            entity.Property(p => p.SalePrice)
                .HasPrecision(18, 2);

            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.Property(s => s.Description)
                .HasMaxLength(500);

            entity.HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(c => c.Name)
                .IsUnique();
        });
        modelBuilder.Entity<EmployeePayment>(entity =>
        {
            entity.Property(p => p.Amount)
                .HasPrecision(18, 2);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.HasOne(p => p.Employee)
                .WithMany()
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
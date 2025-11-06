using Microsoft.EntityFrameworkCore;

public class DBContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<TransactionLedger> TransactionLedgers { get; set; }

    public DBContext(DbContextOptions<DBContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (!options.IsConfigured)
        {
            options.UseNpgsql(Environment.GetEnvironmentVariable("DB_CONNECTION_STRING"));
        }
    }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasMany(u => u.SentPayments)
            .WithOne(p => p.Sender)
            .HasForeignKey(p => p.FromUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasMany(u => u.ReceivedPayments)
            .WithOne(p => p.Receiver)
            .HasForeignKey(p => p.ToUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<User>()
            .HasMany(u => u.LedgerEntries)
            .WithOne()
            .HasForeignKey(t => t.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Payment>()
            .HasMany(p => p.LedgerEntries)
            .WithOne()
            .HasForeignKey(t => t.PaymentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
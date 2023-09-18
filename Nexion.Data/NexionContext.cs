using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using Nexion.Data.Models.Clients;
using Nexion.Data.Models.Common;
using Nexion.Util.Configurations;

namespace Nexion.Data
{
    public partial class NexionContext : DbContext
    {
        private readonly IOptions<DataBaseConfiguration> options;
        public NexionContext(IOptions<DataBaseConfiguration> options)
        {
            this.options = options;
        }

        public virtual DbSet<Bill> Bills { get; set; }

        public virtual DbSet<Client> Clients { get; set; }

        public virtual DbSet<ClientBill> ClientBills { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            string connectionString = this.options.Value.DefaultConnection;
            optionsBuilder.UseSqlite(connectionString);
        }

        public override int SaveChanges()
        {
            foreach (var entry in base.ChangeTracker.Entries<BaseEntity>()
                .Where(q => q.State == EntityState.Added || q.State == EntityState.Modified))
            {
                entry.Entity.DateModified = DateTime.Now;

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = DateTime.Now;
                }
            }
            return base.SaveChanges();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bill>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Bill__3213E83FC459F805");

                entity.ToTable("Bill");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Period)
                    .HasMaxLength(6)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Client>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Client__3213E83F9852CE71");

                entity.ToTable("Client");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasMaxLength(256);
            });

            modelBuilder.Entity<ClientBill>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__Client_B__3213E83FC506EC68");

                entity.ToTable("Client_Bill");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Amount).HasColumnType("decimal(16, 2)");
                entity.Property(e => e.IdBill).HasColumnName("id_Bill");
                entity.Property(e => e.IdClient).HasColumnName("id_Client");
                entity.Property(e => e.InvoicePaid)
                    .HasColumnType("datetime")
                    .HasColumnName("Invoice_Paid");
                entity.Property(e => e.State)
                    .HasMaxLength(100)
                    .HasDefaultValueSql("('Pending')");

                entity.HasOne(d => d.IdBillNavigation).WithMany(p => p.ClientBills)
                    .HasForeignKey(d => d.IdBill)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Client_Bi__id_Bi__3E52440B");

                entity.HasOne(d => d.IdClientNavigation).WithMany(p => p.ClientBills)
                    .HasForeignKey(d => d.IdClient)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Client_Bi__id_Cl__3D5E1FD2");
            });

            modelBuilder.Seed();

            OnModelCreatingPartial(modelBuilder);
        }
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

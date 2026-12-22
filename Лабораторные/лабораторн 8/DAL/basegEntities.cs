using Microsoft.EntityFrameworkCore; // Обязательно
using Domain;

namespace DAL
{
    public class basegEntities : DbContext
    {
       
        public basegEntities(DbContextOptions<basegEntities> options) : base(options) { } //создание контекста 

        public virtual DbSet<client> client { get; set; }
        public virtual DbSet<subscription> subscription { get; set; }

        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");

            modelBuilder.Entity<client>()
                .ToTable("client")
                .HasKey(c => c.client_id);

            modelBuilder.Entity<client>()
                .Property(c => c.full_name).HasMaxLength(150).IsRequired();
            modelBuilder.Entity<client>()
                .Property(c => c.contacts).HasMaxLength(200);
            modelBuilder.Entity<client>()
                .Property(c => c.gender).HasMaxLength(1);

            modelBuilder.Entity<subscription>()
                .ToTable("subscription")
                .HasKey(s => s.subscription_id);

            modelBuilder.Entity<subscription>()
                .Property(s => s.final_cost).HasPrecision(10, 2);
            modelBuilder.Entity<subscription>()
                .Property(s => s.cost).HasPrecision(10, 2);
            modelBuilder.Entity<subscription>()
                .Property(s => s.discount).HasPrecision(10, 2);
            modelBuilder.Entity<subscription>()
                .Property(s => s.social_discount).HasPrecision(10, 2);

            
            modelBuilder.Entity<subscription>()
                .HasOne(s => s.client)
                .WithMany(c => c.subscription)
                .HasForeignKey(s => s.client_id);
        }
    }
}
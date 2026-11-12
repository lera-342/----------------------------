using System.Data.Entity;

namespace DAL
{
    public class basegEntities : DbContext
    {
        public basegEntities() : base("name=basegEntities") { }

        public virtual DbSet<client> client { get; set; }
        public virtual DbSet<subscription> subscription { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            modelBuilder.Entity<subscription>()
                .ToTable("subscription");

            modelBuilder.Entity<subscription>()
                .Property(s => s.final_cost)
                .HasPrecision(10, 2);

            modelBuilder.Entity<subscription>()
                .HasKey(s => s.subscription_id);
        }
    }
}
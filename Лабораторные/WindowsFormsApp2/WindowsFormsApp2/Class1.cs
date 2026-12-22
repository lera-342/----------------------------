using System.Data.Entity;
using WindowsFormsApp2;

namespace WindowsFormsApp2
{
    public partial class basegEntities : DbContext
    {
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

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